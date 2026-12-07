# BlazorIA

Interactive web application built with **.NET 10** and **Blazor Server** that integrates multiple Large Language Model (LLM) providers, tool execution with human approval (**Human-in-the-Loop**), and a complete **RAG (Retrieval-Augmented Generation)** workflow over internal Markdown documentation using **Microsoft.Extensions.AI** and **Azure AI Search**.

---

## System Architecture

The project follows a modular architecture based on interfaces and native ASP.NET Core dependency injection, decoupling the user interface, conversational orchestration, AI providers, and vector storage.

```mermaid
flowchart TB
    subgraph UI["Presentation Layer (Blazor Interactive Server)"]
        P1["Chat.razor (/)"]
        P2["ChatRag.razor (/chat-rag)"]
        P3["SubirArchivos.razor (/subir-archivos)"]
        P4["VerMarkdown.razor (/documentos/{Nombre})"]
    end

    subgraph Core["AI Orchestration Layer"]
        CB1["ChatBotReal (Keyed: chat-1)"]
        CB2["ChatBotRag (Keyed: chat-2)"]
        Factory["IChatClientFactory / ChatClientFactory"]
        Tools["Tools + ApprovalRequiredAIFunction (HITL)"]
    end

    subgraph Providers["LLM Providers (Microsoft.Extensions.AI)"]
        OAI["OpenAI (gpt-5-nano)"]
        ANT["Anthropic (claude-haiku-5-5)"]
        OLL["Ollama Local (qwen3.5:2b)"]
    end

    subgraph RAG["RAG & Ingestion Pipeline"]
        Emb["IEmbeddingGenerator (OllamaApiClient)"]
        VS["IVectorStore / VectorStoreClientAzureSearch"]
        Idx["ServicioIndiceRagAzureSearch (HNSW)"]
        Search["IServicioRag / ServicioRAGAzureSearch"]
        Repo["IRepositorioMarkdown / RepositorioMarkDownLocal"]
    end

    subgraph Data["Persistence & External Services"]
        AzSearch[("Azure AI Search")]
        SQL[("SQL Server (EF Core 10)")]
        WeatherAPI["WeatherAPI.com"]
    end

    P1 --> CB1
    P2 --> CB2
    P3 --> VS
    P4 --> Repo

    CB1 --> Factory
    CB1 --> Tools
    CB2 --> Factory
    CB2 --> Search

    Factory --> OAI
    Factory --> ANT
    Factory --> OLL

    Tools --> WeatherAPI
    VS --> Emb
    VS --> Idx
    VS --> AzSearch
    Search --> Emb
    Search --> AzSearch
```

### Key Architectural Decisions

1. **Provider Abstraction (`Microsoft.Extensions.AI`)**:
   - `IChatClientFactory` (`ChatClientFactory`) centralizes `IChatClient` instantiation according to the catalog defined in `Utilidades/ModelosIA.cs`.
   - Every client is wrapped with `.AsBuilder().UseFunctionInvocation().Build(_sp)`, enabling *Tool Calling* uniformly regardless of the provider (OpenAI, Anthropic, or Ollama).
2. **Keyed Services**:
   - `IChatBot` is registered in `Program.cs` with two key-isolated implementations:
     - `"chat-1"` → `ChatBotReal`: General-purpose chat with streaming, cooperative cancellation (`CancellationTokenSource`), and tool support.
     - `"chat-2"` → `ChatBotRag`: Specialized chat for querying internal documents with vector retrieval and source citations.
3. **Human-in-the-Loop (HITL) for Tool Calling**:
   - In `Tools/Tools.cs`, sensitive actions (such as `EnviaCorreo`) are wrapped with `ApprovalRequiredAIFunction`.
   - When an approval request (`ToolApprovalRequestContent`) is intercepted, the chatbot pauses execution and exposes a `SolicitudAprobacionUI` object so the user can explicitly approve or reject it from the UI before the function runs.
4. **Decoupled RAG Pipeline**:
   - **Ingestion**: `VectorStoreClientAzureSearch` splits `.md` files into 1,200-character chunks, generates embeddings via `IEmbeddingGenerator<string, Embedding<float>>`, and automatically creates the Azure AI Search index (`ServicioIndiceRagAzureSearch`) using the **HNSW** algorithm (`1024` dimensions in `DocumentoRag`).
   - **Retrieval**: `ServicioRAGAzureSearch` vectorizes the user's query, runs a *K-Nearest Neighbors* search (`top = 3`), and filters by similarity (`scoreMinimo = 0.6F`).
   - **In-Memory Alternative**: The project also includes implementations based on `CommunityToolkit.VectorData.InMemory` (`ServicioRagMemoria`, `ServicioDocumentosEnMemoria`).

---

## Key Features

- **Real-Time Multi-Model Chat**: Response streaming with dynamic model switching (`gpt-5-nano`, `claude-haiku-5-5`, `qwen3.5:2b`) and in-flight generation cancellation.
- **Tool Calling with Manual Approval**:
  - Current weather lookup (`ServicioClimaOpenWeather`).
  - Weather condition evaluation (`ServicioEvaluaCondiciones`).
  - Mock email reading and sending (`ServicioObtenerCorreoFalso`, `ServicioEnviarCorreoFalso` with HITL approval).
  - People directory lookup (`IServicioPersonas`).
- **Document Assistant (RAG)**: Answers grounded in internal documents with interactive source citation cards.
- **Markdown Upload & Indexing**: Multi-file `.md` upload from the web UI (`/subir-archivos`) with progress tracking and cancellation.
- **Document Viewer**: Renders Markdown files to HTML using **Markdig** (`/documentos/{Nombrearchivo}`).
- **Container-Ready**: Includes a multi-stage `Dockerfile` for .NET 10.

---

## Project Structure

```text
BlazorIA/
├── BlazorIA.slnx                          # .NET solution file
├── BlazorIA.csproj                        # Dependencies and net10.0 configuration
├── Program.cs                             # DI, Middleware, and Blazor Server setup
├── Dockerfile                             # Multi-stage SDK/ASP.NET 10 image
├── .dockerignore                          # Docker build context exclusions
├── .gitignore                             # Git exclusions
├── README.md                              # Project documentation
├── Archivos-markdown/                     # Internal Markdown knowledge base (.md)
├── Components/
│   ├── Layout/                            # MainLayout, NavMenu, Footer, ReconnectModal
│   └── Pages/                             # Chat, ChatRag, SubirArchivos, VerMarkdown, Weather
├── Controllers/                           # WeatherController (REST API)
├── Datos/                                 # ApplicationDbContext (EF Core + Seed Data)
├── DTOs/                                  # MensajeChatUI, ArchivoCitado, SolicitudAprobacionUI
├── Entidades/                             # Persona entity
├── Interfaz/                              # Contracts (IChatBot, IChatClientFactory, IServicioRag, IVectorStore, etc.)
├── Migrations/                            # Entity Framework Core migrations
├── Modelo/                                # ChatInputModel, FragmentoDocumentoVector, WeatherForecast
├── RAG/
│   ├── Chatbots/                          # ChatbotRag
│   ├── Modelos/                           # DocumentoRag, RespuestaBusquedaRAG, MetadataFuentes
│   └── Servicios/                         # Azure AI Search, RepositorioMarkDownLocal, and InMemory services
├── Servicios/
│   ├── ChatBots/                          # ChatBotReal, ChatBotFalso
│   ├── ChatClientFactory.cs               # LLM client factory
│   └── ...                                # Weather, email, and people services
├── Tools/                                 # AITools and ApprovalRequiredAIFunction definitions
└── Utilidades/                            # ModelosIA catalog and utilities
```

---

## Tech Stack

| Category | Technology / Package |
| :--- | :--- |
| **Framework** | .NET 10 (`net10.0`), Blazor Interactive Server |
| **AI Orchestration** | `Microsoft.Extensions.AI` (`10.9.0`), `Microsoft.Extensions.AI.OpenAI` (`10.9.0`) |
| **LLM Providers** | `Anthropic` (`12.16.0`), `OllamaSharp` (`5.5.0`), OpenAI |
| **Vector Search / RAG** | `Azure.Search.Documents` (`12.0.0`), `CommunityToolkit.VectorData.InMemory` (`1.0.1`) |
| **Data / ORM** | `Microsoft.EntityFrameworkCore.SqlServer`, `Sqlite`, `Design`, `Tools` (`10.0.12`) |
| **Markdown Rendering** | `Markdig` (`1.4.2`) |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **SQL Server / LocalDB** (or configure SQLite in `Program.cs` if running without SQL Server).
- **Ollama** running locally (required for `IEmbeddingGenerator` and the local `qwen3.5:2b` model).
- An **Azure AI Search** resource (for `/chat-rag` and `/subir-archivos`).
- API keys for the providers you use (OpenAI, Anthropic, WeatherAPI).

---

## Configuration

The project already has `UserSecretsId` configured in `BlazorIA.csproj`. Manage all keys using **User Secrets** in local development or **Environment Variables** in production (never commit `.env` files or real credentials to the repository).

### Requirement for Ollama (`qwen3.5:2b`) and Embeddings (RAG)

To select the **Ollama** model in the app's model selector or use the **RAG** features (`/chat-rag` and `/subir-archivos`), you must:
1. Have the **Ollama** service/API running (by default at `http://localhost:11434`, via `ollama serve` or the desktop app).
2. Have both the chat model (`ollama pull qwen3.5:2b`) and the embedding model configured in `MODELO_GENERA_EMBEDDINGS` pulled in Ollama.
3. Have both **`OLLAMA_API`** and **`MODELO_GENERA_EMBEDDINGS`** configured.

### Option A: User Secrets (Local development only)

> This option applies **only to local development** on your machine (for production, Docker, or cloud deployments, use **Option B: Environment Variables**).

```bash
# LLM Providers & Embeddings
dotnet user-secrets set "OPENAI_LLAVE" "your-openai-api-key"
dotnet user-secrets set "ANTHROPIC_LLAVE" "your-anthropic-api-key"
dotnet user-secrets set "OLLAMA_API" "http://localhost:11434"
dotnet user-secrets set "MODELO_GENERA_EMBEDDINGS" "your-ollama-embeddings-model"

# Azure AI Search (RAG)
dotnet user-secrets set "AzureSearch:EndPoint" "https://<your-service>.search.windows.net"
dotnet user-secrets set "AzureSearch:ApiKey" "your-admin-or-query-key"
dotnet user-secrets set "AzureSearch:IndexName" "your-index-name"

# Weather Tool (WeatherAPI.com)
dotnet user-secrets set "CLIMA_API_KEY" "your-weatherapi-key"

# Database (optional if overriding appsettings.json)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=PersonasDB;Trusted_Connection=True;TrustServerCertificate=True"
```

### Option B: Environment Variables (Correct syntax)

In ASP.NET Core, nested configuration sections (such as `AzureSearch` or `ConnectionStrings`) use a **double underscore (`__`)** instead of a colon (`:`).

**PowerShell (Windows):**
```powershell
$env:OPENAI_LLAVE = "your-openai-api-key"
$env:ANTHROPIC_LLAVE = "your-anthropic-api-key"
$env:OLLAMA_API = "http://localhost:11434"
$env:MODELO_GENERA_EMBEDDINGS = "your-ollama-embeddings-model"
$env:AzureSearch__EndPoint = "https://<your-service>.search.windows.net"
$env:AzureSearch__ApiKey = "your-admin-or-query-key"
$env:AzureSearch__IndexName = "your-index-name"
$env:CLIMA_API_KEY = "your-weatherapi-key"
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=PersonasDB;Trusted_Connection=True;TrustServerCertificate=True"
```

**Bash (Linux / macOS / Render / Production):**
```bash
export OPENAI_LLAVE="your-openai-api-key"
export ANTHROPIC_LLAVE="your-anthropic-api-key"
export OLLAMA_API="http://localhost:11434"
export MODELO_GENERA_EMBEDDINGS="your-ollama-embeddings-model"
export AzureSearch__EndPoint="https://<your-service>.search.windows.net"
export AzureSearch__ApiKey="your-admin-or-query-key"
export AzureSearch__IndexName="your-index-name"
export CLIMA_API_KEY="your-weatherapi-key"
export ConnectionStrings__DefaultConnection="Server=(localdb)\\MSSQLLocalDB;Database=PersonasDB;Trusted_Connection=True;TrustServerCertificate=True"
```

> **Note on Embeddings:** The `DocumentoRag` model defines `[VectorSearchField(VectorSearchDimensions = 1024, ...)]`. Make sure the embedding model configured in `MODELO_GENERA_EMBEDDINGS` outputs `1024`-dimensional vectors (or update the attribute in `RAG/Modelos/DocumentoRag.cs` if you use another size, such as `1536`).

---

## Running the Application

### Local Execution

1. Clone the repository and restore dependencies:
   ```bash
   git clone <repository-url>
   cd BlazorIA
   dotnet restore
   ```
2. Apply database migrations (if using SQL Server):
   ```bash
   dotnet ef database update
   ```
3. Start the application:
   ```bash
   dotnet run
   ```
   By default, the app will be available at `https://localhost:7194` and `http://localhost:5113`.

### Running with Docker

```bash
docker build -t blazoria .
docker run -p 10000:10000 \
  -e OPENAI_LLAVE="your-api-key" \
  -e ANTHROPIC_LLAVE="your-api-key" \
  -e OLLAMA_API="http://host.docker.internal:11434" \
  -e MODELO_GENERA_EMBEDDINGS="your-model" \
  -e AzureSearch__EndPoint="https://<your-service>.search.windows.net" \
  -e AzureSearch__ApiKey="your-api-key" \
  -e AzureSearch__IndexName="your-index-name" \
  blazoria
```

---

## Application Routes

| Route | Component | Description |
| :--- | :--- | :--- |
| `/` | `Chat.razor` | Main chat with model selector, streaming, and HITL tool approval. |
| `/chat-rag` | `ChatRag.razor` | RAG chat over internal documents with source citation cards. |
| `/subir-archivos` | `SubirArchivos.razor` | Upload and index `.md` files into Azure AI Search. |
| `/documentos/{Nombrearchivo}` | `VerMarkdown.razor` | HTML viewer for documents stored in `Archivos-markdown/`. |
| `/weather` | `Weather.razor` | Sample weather forecast view. |

---

# Author

José Luis Fuentes Albarez.

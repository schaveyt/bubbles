# AGENTS.md

This file provides guidance to agents when working with code in this repository.

## Build & Run Commands
- `dotnet run --project src/BubbleChat` - Run from project root (not from src/BubbleChat directory)
- `dotnet build` - Build from project root
- No test projects exist in this codebase

## Non-Obvious Project Patterns

### API Configuration (Program.cs lines 27-56)
- Uses custom OpenAI-compatible client with Requesty.ai router, not standard OpenAI
- Hardcoded API key and custom headers (HTTP-Referer, X-Title) are intentional for demo
- Custom HttpClient with specific headers required for the AI service to work
- Vector store database file created in AppContext.BaseDirectory, not project directory

### Vector Store Architecture
- IngestedDocument uses 2D dummy vector (lines 23-24) - required by vector DB but not used
- IngestedChunk uses text-to-vector mapping via `Vector => Text` property (line 23)
- Vector dimensions hardcoded to 1536 for OpenAI text-embedding-3-small model
- SQLite vector collections must call EnsureCollectionExistsAsync() before use

### PDF Ingestion (PDFDirectorySource.cs)
- Uses Semantic Kernel's TextChunker with 200-character chunks (line 67)
- Requires #pragma warning disable SKEXP0050 for experimental API usage
- PDF processing uses UglyToad.PdfPig with specific word extraction pipeline
- Document versioning based on file modification time, not content hash

### Chat Implementation
- System prompt embedded in Chat.razor (lines 27-41) with specific citation XML format
- Search function decorated with [Description] attributes for AI function calling
- Citation format: `<citation filename='string' page_number='number'>exact quote</citation>`
- Chat streaming uses AddMessages with content filtering to exclude TextContent

### Data Directory
- PDF files must be placed in wwwroot/Data/ directory for automatic ingestion
- Ingestion happens at application startup, not on-demand
- Only PDF files are supported by default ingestion source
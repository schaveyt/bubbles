# Project Documentation Rules (Non-Obvious Only)

## Architecture Context
- "BubbleChat" is a Blazor Server app with semantic search over PDF documents
- Uses custom OpenAI-compatible client (Requesty.ai router), not standard OpenAI SDK
- Vector store is SQLite-based with Microsoft.SemanticKernel.Connectors.SqliteVec

## Component Organization
- Chat components in Components/Pages/Chat/ - not typical Pages/ structure
- Services/ contains vector store models (IngestedChunk, IngestedDocument) and search logic
- wwwroot/Data/ is the PDF ingestion source directory (not typical data storage)

## Non-Standard Patterns
- IngestedDocument has unused vector field - required by vector DB but not utilized
- PDF processing uses UglyToad.PdfPig with specific DocstrumBoundingBoxes extraction
- System prompt embedded directly in Chat.razor component (lines 27-41)
- Function calling uses [Description] attributes for AI tool discovery

## Configuration Quirks
- API key and base URL hardcoded in Program.cs for demo purposes
- Custom HTTP headers (HTTP-Referer, X-Title) required for AI service
- Vector store database created in AppContext.BaseDirectory, not project directory
- No test projects exist - this is a demo/template application
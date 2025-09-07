# Project Architecture Rules (Non-Obvious Only)

## Vector Store Design Constraints
- IngestedDocument requires dummy 2D vector despite being unused (vector DB requirement)
- IngestedChunk.Vector maps to Text property - not actual vector storage
- SQLite vector collections need explicit EnsureCollectionExistsAsync() initialization
- Vector dimensions hardcoded to 1536 for OpenAI text-embedding-3-small compatibility

## AI Service Architecture
- Custom OpenAI client with Requesty.ai router instead of direct OpenAI integration
- HttpClient pipeline requires specific headers (HTTP-Referer, X-Title) for service routing
- Function calling relies on [Description] attributes for AI tool discovery
- Chat streaming filters TextContent from message history to prevent duplication

## Data Flow Patterns
- PDF ingestion happens at startup, not on-demand (blocking application start)
- Document versioning uses file modification time, creating tight coupling to filesystem
- Vector store database created in AppContext.BaseDirectory, not configurable location
- Search results formatted as XML for citation parsing by AI model

## Component Coupling
- System prompt embedded in Chat.razor component - not externalized configuration
- SemanticSearch service tightly coupled to specific vector collection types
- PDF processing pipeline hardcoded to UglyToad.PdfPig with DocstrumBoundingBoxes
- Citation format strictly enforced in XML schema for AI parsing
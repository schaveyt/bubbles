# Project Coding Rules (Non-Obvious Only)

## Vector Store Patterns
- IngestedChunk.Vector property maps to Text (line 23) - not a real vector field
- IngestedDocument requires dummy 2D vector [0,0] despite not being used (line 24)
- Must call EnsureCollectionExistsAsync() before any vector collection operations
- Vector dimensions hardcoded to 1536 for text-embedding-3-small compatibility

## API Client Configuration
- Custom HttpClient with HTTP-Referer and X-Title headers required for Requesty.ai router
- OpenAI client uses custom transport pipeline, not standard configuration
- API key and base URL hardcoded in Program.cs for demo purposes (lines 27-29)

## PDF Processing Requirements
- TextChunker requires #pragma warning disable SKEXP0050 for experimental API
- Document versioning uses file modification time, not content hash
- PDF text extraction uses specific UglyToad.PdfPig pipeline with DocstrumBoundingBoxes

## Chat Function Calling
- Search functions must use [Description] attributes for AI function calling
- Citation XML format strictly enforced: `<citation filename='string' page_number='number'>exact quote</citation>`
- Chat streaming filters out TextContent from AddMessages calls
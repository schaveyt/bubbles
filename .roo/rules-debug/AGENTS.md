# Project Debug Rules (Non-Obvious Only)

## Application Startup Issues
- Vector store database created in AppContext.BaseDirectory, not project directory
- PDF ingestion runs at startup - check wwwroot/Data/ directory for source files
- Custom HttpClient headers (HTTP-Referer, X-Title) required for AI service connectivity

## Vector Store Debugging
- EnsureCollectionExistsAsync() must be called before any vector operations
- IngestedDocument uses dummy vector [0,0] - not actual embedding data
- Vector search failures often due to missing collection initialization

## PDF Processing Errors
- Only PDF files in wwwroot/Data/ are automatically ingested
- Document versioning based on file modification time - file changes trigger re-ingestion
- TextChunker experimental API warnings are expected (SKEXP0050)

## Chat Function Failures
- Search function requires [Description] attributes for AI function calling
- Citation format must be exact XML: `<citation filename='string' page_number='number'>exact quote</citation>`
- Streaming responses filter out TextContent - check AddMessages calls
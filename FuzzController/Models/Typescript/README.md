# Generating typescript types

ASP.NET automatically converts models to JSON, but doesn't generate type definitions.

The solution of this is kinda inconvenient. The debug build for this project hosts 
OpenAPI definitions via the swagger UI at /swagger. From here you can download the
definition of the API. We can then generate typescript types using an npm package:

> npx swagger-typescript-api -p ./swagger.json -n FuzzController.ts

This doesn't update with new builds, so you'll need to re-run it when models change.
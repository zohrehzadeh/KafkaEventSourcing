# Social Media Post — CQRS and Event Sourcing

A .NET application separating post commands from read queries, using MongoDB as an event store, Apache Kafka for event delivery, and SQL Server for read-model projections.

## Architecture diagram

The editable diagram is [architecture.puml](architecture.puml), written in **PlantUML**, a text-based UML diagram language. Its layout and colors follow the reference architecture: commands above queries, purple .NET API circles, component interfaces, Kafka between the write and read paths, and separate databases on the right.

### View in VS Code

1. Open Extensions (`Ctrl+Shift+X`).
2. Install **PlantUML** by **jebbs** (extension ID: `jebbs.plantuml`).
3. Configure a renderer as described below.
4. Open [architecture.puml](architecture.puml) in the editor.
5. Right-click **inside the editor** and choose **Preview Current Diagram** (the wording may include `PlantUML`, depending on the extension version). Alternatively, press `Alt+D` or run **PlantUML: Preview Current Diagram** from the Command Palette.

Right-clicking the file in Explorer is not required; the editor context menu and Command Palette are the reliable entry points.

### Renderer setup

For local, private rendering, install a Java runtime compatible with the extension's bundled PlantUML version and install Graphviz. Make sure `java` and `dot` are available on your PATH, then restart VS Code. Use the extension's `Local` render setting. The extension normally bundles the PlantUML JAR, so a separate PlantUML command-line installation is not necessary.

Alternatively, configure the extension's `PlantUMLServer` renderer with a server your team controls. Remote rendering sends diagram source to that server; avoid public servers for confidential architecture.

### Export for README preview

GitHub and VS Code's standard Markdown preview do not render `.puml` files inline automatically.

To embed a rendered image:

1. Open `architecture.puml`.
2. Run **PlantUML: Export Current Diagram** from the Command Palette.
3. Choose **SVG** and save the exported image as `architecture.svg` beside this README (move it there if the extension exports to another directory).
4. Add `![CQRS and event sourcing architecture](architecture.svg)` to this section.

Keep the `.puml` source in version control and re-export the SVG whenever the architecture changes. Until an SVG is exported, use the diagram link above and the PlantUML preview.

## Reading the architecture

- **Command path:** HTTP command → dispatcher → command handler → aggregate/event-sourcing handler → event store → MongoDB. The event-sourcing handler also reloads aggregate history for updates.
- **Event delivery:** the current event store saves events and then publishes them through the Kafka producer.
- **Projection path:** Kafka → event consumer → event handlers → post/comment repositories → SQL Server.
- **Query path:** the diagram includes the intended query dispatcher, handlers, and HTTP queries shown in the reference design. These query components are planned, not implemented in the inspected query project.
- **Consistency:** SQL projections are eventually consistent with the event store.

This is a reference-style component diagram, not a statement that all production safeguards are implemented. Recommended improvements include durable event publication (such as a transactional outbox), atomic aggregate-version enforcement, awaited/idempotent projection processing, offset commits after successful SQL writes, cancellation-aware consumer lifetimes, retries, dead-letter handling, authentication, and observability.

## Repository layout

| Directory | Responsibility |
| --- | --- |
| `CQRS-ES/CQRS.Core` | Shared CQRS and event-sourcing abstractions and infrastructure |
| `SM-Post/Post.Cmd` | Command API, aggregate, event persistence, and Kafka producer |
| `SM-Post/Post.Query` | Query API host, Kafka consumer, projection handlers, and SQL repositories |
| `SM-Post/Post.Common` | Shared events and response contracts |
| `docker` | Container-related files |

## Build

From the repository root:

```powershell
dotnet build .\SM-Post\SM-Post.slnx
```

Or, if your terminal is already inside `SM-Post`, run `dotnet build` without changing into `SM-Post` again.

## VS Code development tasks

The workspace includes tasks in `.vscode/tasks.json`:

| Task | Purpose |
| --- | --- |
| `build` | Builds the complete `SM-Post.slnx` solution |
| `docker: dependencies` | Starts Kafka, MongoDB, and SQL Server with Docker Compose |
| `watch: command api` | Runs `Post.Cmd.Api` in watch mode |
| `watch: query api` | Runs `Post.Query.Api` in watch mode |
| `watch` | Runs both APIs in parallel in watch mode |

Recommended workflow:

1. Press `Ctrl+Shift+P` and select **Tasks: Run Task**.
2. Run `docker: dependencies`.
3. Run `watch` to start both APIs.

Watch mode rebuilds and restarts each API when source files change.

### Development endpoints

| API | HTTP | HTTPS |
| --- | --- | --- |
| Command API | `http://localhost:5034` | `https://localhost:7299` |
| Query API | `http://localhost:5071` | `https://localhost:7050` |

The watch tasks set `ASPNETCORE_ENVIRONMENT=Development` and `KAFKA_TOPIC=SocialMediaPostEvents`.

If the Docker task reports that `mydockernetwork` is missing, create it once with:

```powershell
docker network create mydockernetwork
```

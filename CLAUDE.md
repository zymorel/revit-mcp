# revit-mcp — Contexte Claude Code

> Auteur : **Morel Zeulieu**

## Objectif
MCP Server pour piloter Autodesk Revit 2027 depuis Claude Desktop (et Cline/Cursor).
144 outils en 19 groupes (A→S) couvrant tous les domaines BIM : modèle, éléments,
GeoJSON/GIS, LoGeoRef, IDS/QA, création, MEP, structure, vues, familles, pièces,
clash, worksets, phases, export, code dynamique, BIMtoGIS, bSDD, et outils
complémentaires (QA/audit, annotation/graphisme, nomenclatures/Excel, édition).

## Stack
- **MCP Server** : Python + FastMCP (stdio) — `server/server.py`
- **Revit Add-in** : C# multi-version Revit **2024→2027** — `addin/RevitMCPAddin/`
  (net48/API 2024, net8/API 2025+2026, net10/API 2027 ; API Revit via NuGet Nice3point)
- **Transport** : WebSocket `ws://localhost:8765`
- **Clients** : Claude Desktop, Cline, Cursor, BIMtoGIS worker

## Architecture
```
Claude → MCP server Python (stdio) → WebSocket 8765 → Add-in C# → Revit API
```

## Structure du repo
```
revit-mcp/
├── addin/
│   ├── RevitMCPAddin.sln
│   └── RevitMCPAddin/
│       ├── App.cs                    ← IExternalApplication
│       ├── WebSocketServer.cs        ← WS server port 8765
│       ├── ExternalEventBridge.cs    ← Thread-safety Revit
│       ├── CommandDispatcher.cs      ← routage JSON → handler
│       ├── ICommandHandler.cs        ← interface
│       ├── RevitLogger.cs            ← log %AppData%/RevitMCPAddin/
│       ├── Models/                   ← McpRequest, McpResponse
│       ├── Commands/A_Model/         ← 7 tools
│       ├── Commands/B_Elements/      ← 14 tools
│       ├── Commands/C_GeoJson/       ← 5 tools
│       ├── Commands/D_LoGeoRef/      ← 9 tools
│       ├── Commands/E_IDS/           ← 7 tools
│       ├── Commands/F_Create/        ← 14 tools
│       ├── Commands/G_MEP/           ← 9 tools
│       ├── Commands/H_Structure/     ← 5 tools
│       ├── Commands/I_Views/         ← 14 tools
│       ├── Commands/J_Families/      ← 6 tools
│       ├── Commands/K_Spaces/        ← 8 tools
│       ├── Commands/L_Clash/         ← 6 tools
│       ├── Commands/M_Worksets/      ← 6 tools
│       ├── Commands/N_Phases/        ← 5 tools
│       ├── Commands/O_Export/        ← 8 tools
│       ├── Commands/P_DynCode/       ← 4 tools
│       ├── Commands/Q_BIMtoGIS/      ← 4 tools
│       ├── Commands/R_bSDD/          ← 5 tools
│       └── Commands/S_Extra/         ← 16 tools (QA, annotation, nomenclatures/Excel, édition)
└── server/
    ├── server.py                     ← point d'entrée FastMCP
    ├── ws_client.py                  ← helper WebSocket + mode mock
    ├── requirements.txt
    └── tools/                        ← a_model.py ... s_extra.py
```

## Chemins importants
- **API Revit** : NuGet `Nice3point.Revit.Api.RevitAPI` / `...RevitAPIUI` (pas besoin de Revit installé pour builder)
- **Addins Revit** : `%AppData%\Autodesk\Revit\Addins\<année>\RevitMCPAddin.addin` (+ sous-dossier `RevitMCPAddin\`)
- **Claude Desktop config** : `%AppData%\Claude\claude_desktop_config.json`
- **DLL compilée** : `addin\RevitMCPAddin\bin\<R24|R25|R26|R27>\RevitMCPAddin.dll`
- **Log add-in** : `%AppData%\RevitMCPAddin\revit-mcp.log`

## Build C# — multi-version (2024→2027)
Le `.csproj` est multi-configuration : une Configuration par version Revit.
```bash
cd addin/RevitMCPAddin
dotnet build RevitMCPAddin.csproj -c R24   # Revit 2024 → net48
dotnet build RevitMCPAddin.csproj -c R25   # Revit 2025 → net8.0-windows
dotnet build RevitMCPAddin.csproj -c R26   # Revit 2026 → net8.0-windows
dotnet build RevitMCPAddin.csproj -c R27   # Revit 2027 → net10.0-windows
```
Mapping Configuration → runtime/API défini dans le `.csproj` (propriété `RevitApiVersion`).
net48 (2024) nécessite `Microsoft.NETFramework.ReferenceAssemblies` (déjà en PackageReference).

## Déploiement .addin (par version)
Pour chaque version, copier le contenu de `bin\R<xx>\` dans
`%AppData%\Autodesk\Revit\Addins\<année>\RevitMCPAddin\` et placer le manifeste
`RevitMCPAddin.addin` (chemin relatif `RevitMCPAddin\RevitMCPAddin.dll`) à la racine du dossier `<année>`.
```bash
# Exemple Revit 2026 :
robocopy addin\RevitMCPAddin\bin\R26 "%AppData%\Autodesk\Revit\Addins\2026\RevitMCPAddin" /E
```
> Coexiste sans conflit avec l'add-in tiers LuDattilo `mcp-servers-for-revit` (port 8080) : notre add-in écoute sur 8765.

## Python — Installation
```bash
cd server
pip install -r requirements.txt
```

## Mode Mock (sans Revit)
```bash
MCP_REVIT_MODE=mock python server/server.py
```

## Claude Desktop config (claude_desktop_config.json)
```json
{
  "mcpServers": {
    "revit-mcp": {
      "command": "python",
      "args": ["C:\\Users\\morel\\Dev\\bim\\revit-mcp\\server\\server.py"]
    }
  }
}
```

## Ordre de démarrage
1. Démarrer Revit (2024, 2025, 2026 ou 2027 — le add-in se charge automatiquement)
2. Ouvrir un modèle Revit (.rvt)
3. Démarrer Claude Desktop → vérifier l'icône marteau (MCP actif)

## Pattern critique — ExternalEvent (OBLIGATOIRE)
La Revit API n'est PAS thread-safe. Toute action sur le modèle passe par
`ExternalEventBridge.ExecuteOnRevitThread()` qui utilise `ExternalEvent.Raise()`.
Sans ce mécanisme : crash ou `ThreadAccessException` garanti.

## Convention de nommage des commandes
- `snake_case` préfixé par le domaine
- Ex : `get_model_info`, `export_geojson`, `create_wall`, `validate_ids`

## Variables d'environnement
- `REVIT_WS_URL` : URL WebSocket (défaut: `ws://localhost:8765`)
- `REVIT_WS_TIMEOUT` : timeout en secondes (défaut: `30`)
- `MCP_REVIT_MODE` : `mock` pour dev sans Revit

## Statut d'avancement (Juin 2026)
- [x] Build multi-version Revit 2024→2027 (configs R24/R25/R26/R27, API via NuGet) — déployé 2024-2027
- [x] Infrastructure C# : App, WebSocketServer, ExternalEventBridge, Dispatcher
- [x] Groupe A — Modèle & Projet (7 tools)
- [x] Groupe B — Éléments & Paramètres (14 tools)
- [x] Groupe C — GeoJSON/GIS (5 tools)
- [x] Groupe D — LoGeoRef (9 tools)
- [x] Groupe E — IDS/QA (7 tools)
- [x] Groupe F — Création (14 tools)
- [x] Groupe G — MEP (9 tools)
- [x] Groupe H — Structure (5 tools)
- [x] Groupe I — Vues & Feuilles (14 tools)
- [x] Groupe J — Familles (6 tools)
- [x] Groupe K — Espaces & Pièces (8 tools)
- [x] Groupe L — Clash Detection (6 tools)
- [x] Groupe M — Worksets (6 tools)
- [x] Groupe N — Phases 4D (5 tools)
- [x] Groupe O — Export (8 tools)
- [x] Groupe P — Code dynamique (4 tools)
- [x] Groupe Q — BIMtoGIS/Supabase (4 tools)
- [x] Groupe R — bSDD (5 tools)
- [x] Groupe S — Outils complémentaires (16 tools : QA/audit, annotation/graphisme, nomenclatures/Excel, édition) — réimplémentés en natif (dépend. ClosedXML pour Excel)
- [x] MCP Server Python (18 modules tools)
- [ ] Tests end-to-end Revit 2027 réels
- [ ] Validation IDS complète (parser XML buildingSMART)

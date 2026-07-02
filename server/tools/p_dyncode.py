# Auteur : Morel Zeulieu
"""Groupe P — Exécution de code dynamique (4 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def execute_dynamo_script(dyn_path: str, inputs: str = "{}") -> str:
        """Exécute un script Dynamo (.dyn) depuis le MCP.
        Nécessite Dynamo Player ou Dynamo Core installé.

        Args:
            dyn_path: Chemin vers le fichier .dyn
            inputs: JSON objet {node_name: value} pour les inputs Dynamo
        """
        import json as _j
        result = await send_command("execute_dynamo_script", {
            "dyn_path": dyn_path, "inputs": _j.loads(inputs)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def execute_csharp_snippet(code_snippet: str) -> str:
        """Exécute un snippet C# dans le contexte Revit via Roslyn (réflexion).
        PUISSANT mais à utiliser avec précaution.

        Args:
            code_snippet: Code C# à exécuter (a accès à doc, uiApp)
        """
        result = await send_command("execute_csharp_snippet", {"code_snippet": code_snippet})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def execute_revit_command(command_id: str) -> str:
        """Exécute une commande Revit intégrée par son ID.

        Args:
            command_id: ID de la commande Revit (ex: ID_SAVE_FILE, ID_SYNC_WITH_CENTRAL)
        """
        result = await send_command("execute_revit_command", {"command_id": command_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_available_commands() -> str:
        """Liste les commandes Revit disponibles (IDs connus)."""
        result = await send_command("get_available_commands", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

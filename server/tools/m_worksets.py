# Auteur : Morel Zeulieu
"""Groupe M — Worksets & Collaboration (6 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_worksets() -> str:
        """Liste tous les worksets du projet partagé (owner, éléments, statut d'ouverture)."""
        result = await send_command("get_worksets", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_element_workset(element_id: int) -> str:
        """Retourne le workset d'un élément spécifique.

        Args:
            element_id: ID de l'élément
        """
        result = await send_command("get_element_workset", {"element_id": element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def move_to_workset(element_ids: str, workset_id: int) -> str:
        """Déplace des éléments vers un workset.

        Args:
            element_ids: JSON array d'IDs d'éléments
            workset_id: ID du workset cible
        """
        import json as _j
        result = await send_command("move_to_workset", {
            "element_ids": _j.loads(element_ids), "workset_id": workset_id
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_workset(name: str) -> str:
        """Crée un nouveau workset dans le projet partagé.

        Args:
            name: Nom du workset
        """
        result = await send_command("create_workset", {"name": name})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_worksharing_status() -> str:
        """Statut de la collaboration : central/local, emprunts actifs, central path."""
        result = await send_command("get_worksharing_status", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_borrowed_elements() -> str:
        """Liste les éléments empruntés (verrouillés) par d'autres utilisateurs."""
        result = await send_command("get_borrowed_elements", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

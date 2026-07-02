# Auteur : Morel Zeulieu
"""Groupe N — Phases & Séquençage 4D (5 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_phases() -> str:
        """Liste toutes les phases du projet avec leur ordre séquentiel."""
        result = await send_command("get_phases", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_elements_by_phase(phase_name: str, filter: str = "New") -> str:
        """Filtre les éléments par phase.

        Args:
            phase_name: Nom de la phase
            filter: New | Demolished | Existing
        """
        result = await send_command("get_elements_by_phase", {"phase_name": phase_name, "filter": filter})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_element_phase(element_id: int, phase_created: str, phase_demolished: Optional[str] = None) -> str:
        """Modifie la phase de création et/ou démolition d'un élément.

        Args:
            element_id: ID de l'élément
            phase_created: Nom de la phase de création
            phase_demolished: Nom de la phase de démolition (optionnel)
        """
        result = await send_command("set_element_phase", {
            "element_id": element_id,
            "phase_created": phase_created,
            "phase_demolished": phase_demolished
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_phase(name: str, insert_after_phase_id: Optional[int] = None) -> str:
        """Crée une nouvelle phase dans le projet.

        Args:
            name: Nom de la nouvelle phase
            insert_after_phase_id: ID de la phase après laquelle insérer (optionnel)
        """
        result = await send_command("create_phase", {
            "name": name, "insert_after_phase_id": insert_after_phase_id
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_4d_timeline() -> str:
        """Construit une timeline 4D de tous les éléments groupés par phase de création."""
        result = await send_command("get_4d_timeline", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

# Auteur : Morel Zeulieu
"""Groupe H — Structure (5 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_structural_elements(structural_type: Optional[str] = None) -> str:
        """Liste les éléments structuraux du modèle.

        Args:
            structural_type: column | beam | foundation | wall | floor | truss (optionnel)
        """
        result = await send_command("get_structural_elements", {"structural_type": structural_type})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_structural_materials() -> str:
        """Liste les matériaux structuraux utilisés (béton, acier, bois) avec leurs propriétés."""
        result = await send_command("get_structural_materials", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_analytical_model(element_id: int) -> str:
        """Retourne le modèle analytique d'un élément structural (géométrie, appuis, charges).

        Args:
            element_id: ID de l'élément structural
        """
        result = await send_command("get_analytical_model", {"element_id": element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_reinforcement(host_element_id: Optional[int] = None) -> str:
        """Liste les ferraillages (Rebar) dans le modèle.

        Args:
            host_element_id: Filtrer par élément hôte (optionnel)
        """
        result = await send_command("get_reinforcement", {"host_element_id": host_element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def validate_structural_warnings() -> str:
        """Retourne les avertissements structuraux spécifiques du modèle (éléments non-porteurs, etc.)."""
        result = await send_command("validate_structural_warnings", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

# Auteur : Morel Zeulieu
"""Groupe J — Familles & Types (6 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_families(category: Optional[str] = None) -> str:
        """Liste toutes les familles chargées dans le projet.

        Args:
            category: Filtrer par catégorie (optionnel)
        """
        result = await send_command("get_families", {"category": category})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_family_types(family_id: Optional[int] = None, family_name: Optional[str] = None) -> str:
        """Liste les types d'une famille avec leurs paramètres.

        Args:
            family_id: ID de la famille
            family_name: Nom de la famille (alternative à family_id)
        """
        result = await send_command("get_family_types", {"family_id": family_id, "family_name": family_name})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_system_families() -> str:
        """Liste les familles système (murs, dalles, toitures) avec leurs types."""
        result = await send_command("get_system_families", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def load_family(rfa_path: str) -> str:
        """Charge une famille depuis un fichier .rfa dans le projet.

        Args:
            rfa_path: Chemin complet vers le fichier .rfa
        """
        result = await send_command("load_family", {"rfa_path": rfa_path})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_family_type_parameters(family_type_id: int) -> str:
        """Retourne tous les paramètres de type d'un FamilySymbol.

        Args:
            family_type_id: ID du FamilySymbol
        """
        result = await send_command("get_family_type_parameters", {"family_type_id": family_type_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_family_type(source_type_id: int, new_type_name: str, parameters: str = "{}") -> str:
        """Duplique un type existant avec de nouveaux paramètres.

        Args:
            source_type_id: ID du type source à dupliquer
            new_type_name: Nom du nouveau type
            parameters: JSON objet {param_name: value} pour le nouveau type
        """
        import json as _j
        result = await send_command("create_family_type", {
            "source_type_id": source_type_id,
            "new_type_name": new_type_name,
            "parameters": _j.loads(parameters)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

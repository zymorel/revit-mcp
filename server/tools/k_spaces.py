# Auteur : Morel Zeulieu
"""Groupe K — Espaces, Pièces & Zones (8 tools)"""
import json
from typing import Optional, List


def register(mcp, send_command):

    @mcp.tool()
    async def get_rooms() -> str:
        """Liste toutes les pièces du projet avec surface, périmètre, volume, département."""
        result = await send_command("get_rooms", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_room_by_point(x: float, y: float, z: float = 0.0, level: Optional[str] = None) -> str:
        """Retourne la pièce contenant un point 3D.

        Args:
            x, y, z: Coordonnées du point en mètres (coord projet)
            level: Nom du niveau (optionnel)
        """
        result = await send_command("get_room_by_point", {"x": x, "y": y, "z": z, "level": level})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_areas() -> str:
        """Liste toutes les zones (Areas) par schéma de surfaces."""
        result = await send_command("get_areas", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_spaces() -> str:
        """Liste les espaces MEP (Spaces) avec conditions thermiques."""
        result = await send_command("get_spaces", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_room_separation_lines() -> str:
        """Retourne les lignes de séparation de pièces du modèle."""
        result = await send_command("get_room_separation_lines", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def check_room_compliance(required_params: str) -> str:
        """Vérifie la conformité des pièces (paramètres obligatoires présents et remplis).

        Args:
            required_params: JSON array de noms de paramètres requis (ex: ["Department", "Number"])
        """
        import json as _j
        result = await send_command("check_room_compliance", {
            "required_params": _j.loads(required_params)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_room_tags(view_id: int) -> str:
        """Retourne les étiquettes de pièces dans une vue.

        Args:
            view_id: ID de la vue
        """
        result = await send_command("get_room_tags", {"view_id": view_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_room_tags(view_id: int, tag_type: Optional[str] = None) -> str:
        """Place des étiquettes sur toutes les pièces d'une vue.

        Args:
            view_id: ID de la vue
            tag_type: Type d'étiquette (optionnel)
        """
        result = await send_command("create_room_tags", {"view_id": view_id, "tag_type": tag_type})
        return json.dumps(result, ensure_ascii=False, indent=2)

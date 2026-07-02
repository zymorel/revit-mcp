# Auteur : Morel Zeulieu
"""Groupe B — Éléments & Paramètres (14 tools)"""
import json
from typing import Optional, List


def register(mcp, send_command):

    @mcp.tool()
    async def get_elements(
        category: Optional[str] = None,
        level: Optional[str] = None,
        family: Optional[str] = None,
        type_name: Optional[str] = None,
    ) -> str:
        """Liste les éléments Revit selon des critères combinables.

        Args:
            category: Catégorie Revit (ex: Walls, Floors, Doors, Rooms, Ducts, Pipes...)
            level: Filtrer par niveau (ex: Niveau 0)
            family: Filtrer par nom de famille
            type_name: Filtrer par nom de type
        """
        result = await send_command("get_elements", {
            "category": category, "level": level,
            "family": family, "type_name": type_name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_element_by_id(element_id: int) -> str:
        """Retourne toutes les propriétés d'un élément Revit par son ID.

        Args:
            element_id: ID Revit de l'élément
        """
        result = await send_command("get_element_by_id", {"element_id": element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_element_parameters(element_id: int) -> str:
        """Retourne tous les paramètres (built-in + partagés) d'un élément.

        Args:
            element_id: ID Revit de l'élément
        """
        result = await send_command("get_element_parameters", {"element_id": element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_element_parameter(element_id: int, parameter_name: str, value: str) -> str:
        """Modifie la valeur d'un paramètre d'un élément Revit.

        Args:
            element_id: ID Revit de l'élément
            parameter_name: Nom du paramètre
            value: Nouvelle valeur (sera convertie selon le type du paramètre)
        """
        result = await send_command("set_element_parameter", {
            "element_id": element_id, "parameter_name": parameter_name, "value": value
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_element_parameters_bulk(elements: str) -> str:
        """Modifie plusieurs paramètres sur plusieurs éléments en une seule passe.

        Args:
            elements: JSON array: [{"id": 123, "params": {"NomParam": "valeur"}}]
        """
        import json as _json
        result = await send_command("set_element_parameters_bulk", {
            "elements": _json.loads(elements)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_element_geometry(element_id: int, detail_level: str = "Medium") -> str:
        """Retourne la géométrie d'un élément (volume, surface, BoundingBox, sommets).

        Args:
            element_id: ID Revit de l'élément
            detail_level: Coarse, Medium ou Fine
        """
        result = await send_command("get_element_geometry", {
            "element_id": element_id, "detail_level": detail_level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_selected_elements() -> str:
        """Retourne les éléments actuellement sélectionnés dans Revit."""
        result = await send_command("get_selected_elements", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def select_elements_by_ids(element_ids: str) -> str:
        """Sélectionne des éléments dans Revit par leurs IDs.

        Args:
            element_ids: JSON array d'IDs (ex: [100, 101, 102])
        """
        import json as _json
        result = await send_command("select_elements_by_ids", {
            "element_ids": _json.loads(element_ids)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def delete_elements(element_ids: str) -> str:
        """Supprime des éléments Revit par leurs IDs. IRRÉVERSIBLE depuis MCP.

        Args:
            element_ids: JSON array d'IDs à supprimer
        """
        import json as _json
        result = await send_command("delete_elements", {
            "element_ids": _json.loads(element_ids)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def move_element(element_id: int, dx: float, dy: float, dz: float = 0.0) -> str:
        """Déplace un élément par un vecteur de translation en mètres.

        Args:
            element_id: ID Revit de l'élément
            dx: Déplacement X en mètres
            dy: Déplacement Y en mètres
            dz: Déplacement Z en mètres
        """
        result = await send_command("move_element", {
            "element_id": element_id, "dx": dx, "dy": dy, "dz": dz
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def copy_element(element_id: int, target_x: float, target_y: float, target_z: float = 0.0) -> str:
        """Copie un élément vers un point cible (translation en mètres).

        Args:
            element_id: ID de l'élément source
            target_x, target_y, target_z: Décalage de copie en mètres
        """
        result = await send_command("copy_element", {
            "element_id": element_id,
            "target_point": {"x": target_x, "y": target_y, "z": target_z}
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def mirror_element(element_id: int, axis: str = "X") -> str:
        """Crée un miroir d'un élément selon un axe (X ou Y).

        Args:
            element_id: ID de l'élément
            axis: Axe de miroir (X ou Y)
        """
        result = await send_command("mirror_element", {"element_id": element_id, "axis": axis})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def rotate_element(element_id: int, angle_degrees: float, axis_x: float = 0.0, axis_y: float = 0.0) -> str:
        """Fait pivoter un élément autour d'un point.

        Args:
            element_id: ID de l'élément
            angle_degrees: Angle de rotation en degrés
            axis_x, axis_y: Point de pivot en mètres
        """
        result = await send_command("rotate_element", {
            "element_id": element_id,
            "angle_degrees": angle_degrees,
            "axis_point": {"x": axis_x, "y": axis_y}
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_element_count_by_category() -> str:
        """Comptage rapide de tous les éléments par catégorie Revit.
        Utile pour un état du modèle ou des rapports QTO rapides."""
        result = await send_command("get_element_count_by_category", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

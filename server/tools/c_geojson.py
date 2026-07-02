# Auteur : Morel Zeulieu
"""Groupe C — Géométrie & GIS / Export GeoJSON (5 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def export_geojson(
        category: str = "Walls",
        level: Optional[str] = None,
        ifc_type: Optional[str] = None,
        crs: str = "EPSG:4326",
    ) -> str:
        """Exporte les éléments Revit en GeoJSON géoréférencé WGS84.
        Applique le géoréférencement du projet (SiteLocation + ProjectPosition).
        Le résultat est consommable directement par QGIS, MapLibre, Supabase.

        Args:
            category: Catégorie Revit (Walls, Floors, Rooms, Columns...)
            level: Filtrer par niveau
            ifc_type: Filtrer par type IFC
            crs: Système de coordonnées cible (défaut EPSG:4326)
        """
        result = await send_command("export_geojson", {
            "category": category, "level": level, "ifc_type": ifc_type, "crs": crs
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_geojson_to_file(
        output_path: str,
        category: str = "Walls",
        level: Optional[str] = None,
    ) -> str:
        """Exporte les éléments Revit en GeoJSON et écrit le fichier sur disque.

        Args:
            output_path: Chemin complet du fichier de sortie (.geojson)
            category: Catégorie Revit
            level: Filtrer par niveau
        """
        result = await send_command("export_geojson_to_file", {
            "output_path": output_path, "category": category, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_bounding_boxes(category: str = "Walls", level: Optional[str] = None) -> str:
        """Retourne les BoundingBox de tous les éléments d'une catégorie en mètres (coordonnées projet).

        Args:
            category: Catégorie Revit
            level: Filtrer par niveau
        """
        result = await send_command("get_bounding_boxes", {"category": category, "level": level})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_floor_plan_geometry(level: Optional[str] = None, categories: Optional[str] = None) -> str:
        """Projette la géométrie des murs en 2D (plan de niveau) en mètres.

        Args:
            level: Nom du niveau
            categories: Catégories à inclure (JSON array)
        """
        result = await send_command("get_floor_plan_geometry", {"level": level})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def convert_coordinates(
        x: float, y: float, z: float = 0.0, from_crs: str = "internal"
    ) -> str:
        """Convertit des coordonnées entre référentiels Revit.

        Args:
            x, y, z: Coordonnées source
            from_crs: Référentiel source (internal=pieds Revit, project=mètres projet, wgs84)
        """
        result = await send_command("convert_coordinates", {
            "x": x, "y": y, "z": z, "from_crs": from_crs
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

# Auteur : Morel Zeulieu
"""Groupe I — Vues, Feuilles & Annotations (14 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_views(view_type: Optional[str] = None) -> str:
        """Liste toutes les vues du projet.

        Args:
            view_type: FloorPlan | Section | Elevation | 3D | Schedule | Legend | Sheet (optionnel)
        """
        result = await send_command("get_views", {"view_type": view_type})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_active_view() -> str:
        """Retourne les informations de la vue actuellement active dans Revit."""
        result = await send_command("get_active_view", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_active_view(view_id: int) -> str:
        """Passe Revit sur une vue spécifiée.

        Args:
            view_id: ID de la vue à activer
        """
        result = await send_command("set_active_view", {"view_id": view_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_sheets() -> str:
        """Liste toutes les feuilles du projet avec numéro, nom et vues associées."""
        result = await send_command("get_sheets", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_floor_plan_view(level_name: str, view_name: Optional[str] = None, view_template: Optional[str] = None) -> str:
        """Crée un plan de niveau pour un niveau donné.

        Args:
            level_name: Nom du niveau (ex: Niveau 1)
            view_name: Nom de la vue (optionnel)
            view_template: Gabarit de vue à appliquer (optionnel)
        """
        result = await send_command("create_floor_plan_view", {
            "level_name": level_name, "view_name": view_name, "view_template": view_template
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_section_view(start_x: float, start_y: float, end_x: float, end_y: float, depth: float = 5.0, view_name: Optional[str] = None) -> str:
        """Crée une vue de coupe.

        Args:
            start_x/y, end_x/y: Points de définition de la coupe en mètres
            depth: Profondeur de la coupe en mètres
            view_name: Nom de la vue
        """
        result = await send_command("create_section_view", {
            "start": {"x": start_x, "y": start_y, "z": 0},
            "end": {"x": end_x, "y": end_y, "z": 0},
            "depth": depth, "view_name": view_name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_3d_view(view_name: Optional[str] = None, is_perspective: bool = False) -> str:
        """Crée une vue 3D orthographique ou en perspective.

        Args:
            view_name: Nom de la vue
            is_perspective: True pour vue perspective, False pour isométrique
        """
        result = await send_command("create_3d_view", {
            "view_name": view_name, "is_perspective": is_perspective
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_sheet(number: str, name: str, title_block_type: Optional[str] = None) -> str:
        """Crée une feuille de mise en page.

        Args:
            number: Numéro de feuille (ex: A-001)
            name: Nom de la feuille
            title_block_type: Type de cartouche (optionnel)
        """
        result = await send_command("create_sheet", {
            "number": number, "name": name, "title_block_type": title_block_type
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def add_view_to_sheet(view_id: int, sheet_id: int, position_u: float = 0.5, position_v: float = 0.5) -> str:
        """Place une vue sur une feuille à une position donnée.

        Args:
            view_id: ID de la vue
            sheet_id: ID de la feuille
            position_u, position_v: Position sur la feuille (mètres depuis l'origine)
        """
        result = await send_command("add_view_to_sheet", {
            "view_id": view_id, "sheet_id": sheet_id,
            "position": {"u": position_u, "v": position_v}
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_view_to_image(view_id: int, output_path: str, dpi: int = 150, format: str = "PNG") -> str:
        """Exporte une vue Revit en image.

        Args:
            view_id: ID de la vue
            output_path: Chemin de sortie
            dpi: Résolution (défaut 150)
            format: PNG ou JPEG
        """
        result = await send_command("export_view_to_image", {
            "view_id": view_id, "output_path": output_path, "dpi": dpi, "format": format
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def hide_elements_in_view(element_ids: str, view_id: Optional[int] = None) -> str:
        """Masque des éléments dans une vue.

        Args:
            element_ids: JSON array d'IDs d'éléments
            view_id: ID de la vue (optionnel, vue active par défaut)
        """
        import json as _j
        result = await send_command("hide_elements_in_view", {
            "element_ids": _j.loads(element_ids), "view_id": view_id
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def isolate_elements_in_view(element_ids: str, view_id: Optional[int] = None) -> str:
        """Isole des éléments dans une vue (masque tout le reste).

        Args:
            element_ids: JSON array d'IDs
            view_id: ID de la vue (optionnel)
        """
        import json as _j
        result = await send_command("isolate_elements_in_view", {
            "element_ids": _j.loads(element_ids), "view_id": view_id
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def apply_view_template(view_id: int, template_id: int) -> str:
        """Applique un gabarit de vue.

        Args:
            view_id: ID de la vue cible
            template_id: ID du gabarit à appliquer
        """
        result = await send_command("apply_view_template", {"view_id": view_id, "template_id": template_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def link_dwg_and_activate_view(dwg_path: str, view_id: int, origin_x: float = 0.0, origin_y: float = 0.0) -> str:
        """Lie un fichier DWG et l'active dans une vue.

        Args:
            dwg_path: Chemin vers le fichier DWG
            view_id: ID de la vue cible
            origin_x, origin_y: Point d'origine en mètres
        """
        result = await send_command("link_dwg_and_activate_view", {
            "dwg_path": dwg_path, "view_id": view_id,
            "origin": {"x": origin_x, "y": origin_y}
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

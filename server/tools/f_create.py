# Auteur : Morel Zeulieu
"""Groupe F — Création & Modification d'éléments (14 tools)"""
import json
from typing import Optional, List


def register(mcp, send_command):

    @mcp.tool()
    async def create_wall(
        start_x: float, start_y: float,
        end_x: float, end_y: float,
        level: str, height: float,
        wall_type: Optional[str] = None,
        z: float = 0.0,
        is_structural: bool = False,
    ) -> str:
        """Crée un mur linéaire dans Revit.

        Args:
            start_x, start_y: Point de départ en mètres (coord projet)
            end_x, end_y: Point d'arrivée en mètres
            level: Nom du niveau (ex: Niveau 0)
            height: Hauteur du mur en mètres
            wall_type: Nom du type de mur (optionnel, prend le premier disponible)
            z: Élévation de départ en mètres
            is_structural: True pour mur structural
        """
        result = await send_command("create_wall", {
            "start_point": {"x": start_x, "y": start_y, "z": z},
            "end_point": {"x": end_x, "y": end_y, "z": z},
            "wall_type": wall_type, "level": level,
            "height": height, "is_structural": is_structural
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_floor(boundary_points: str, level: str, floor_type: Optional[str] = None, is_structural: bool = True) -> str:
        """Crée une dalle par courbe de contour.

        Args:
            boundary_points: JSON array de points [{x,y,z}] en mètres
            level: Nom du niveau
            floor_type: Nom du type de dalle (optionnel)
            is_structural: True pour dalle structurale
        """
        import json as _j
        result = await send_command("create_floor", {
            "boundary_points": _j.loads(boundary_points),
            "floor_type": floor_type, "level": level, "is_structural": is_structural
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_roof(boundary_points: str, level: str, roof_type: Optional[str] = None) -> str:
        """Crée une toiture (FootPrint Roof).

        Args:
            boundary_points: JSON array de points [{x,y,z}] en mètres
            level: Nom du niveau
            roof_type: Nom du type de toiture
        """
        import json as _j
        result = await send_command("create_roof", {
            "boundary_points": _j.loads(boundary_points), "level": level, "roof_type": roof_type
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_column(x: float, y: float, level: str, family_type: Optional[str] = None, height: float = 3.0) -> str:
        """Crée un poteau structural ou architectural.

        Args:
            x, y: Position d'insertion en mètres
            level: Nom du niveau
            family_type: Nom du type de famille colonne
            height: Hauteur en mètres
        """
        result = await send_command("create_column", {
            "insertion_point": {"x": x, "y": y, "z": 0},
            "family_type": family_type, "level": level, "height": height
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_beam(start_x: float, start_y: float, end_x: float, end_y: float, level: str, family_type: Optional[str] = None) -> str:
        """Crée une poutre structurale.

        Args:
            start_x, start_y: Point de départ en mètres
            end_x, end_y: Point d'arrivée en mètres
            level: Nom du niveau
            family_type: Nom du type de poutre
        """
        result = await send_command("create_beam", {
            "start_point": {"x": start_x, "y": start_y, "z": 0},
            "end_point": {"x": end_x, "y": end_y, "z": 0},
            "family_type": family_type, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_level(name: str, elevation_m: float) -> str:
        """Crée un nouveau niveau dans le projet.

        Args:
            name: Nom du niveau (ex: Niveau 2)
            elevation_m: Élévation en mètres par rapport au niveau 0
        """
        result = await send_command("create_level", {"name": name, "elevation_m": elevation_m})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_grid(start_x: float, start_y: float, end_x: float, end_y: float, name: str) -> str:
        """Crée un axe de grille.

        Args:
            start_x, start_y: Point de départ en mètres
            end_x, end_y: Point d'arrivée en mètres
            name: Nom de la grille (ex: A, 1, B2)
        """
        result = await send_command("create_grid", {
            "start_point": {"x": start_x, "y": start_y, "z": 0},
            "end_point": {"x": end_x, "y": end_y, "z": 0},
            "name": name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_room(x: float, y: float, level: str, name: str, number: str, phase: Optional[str] = None) -> str:
        """Crée une pièce à un point de placement.

        Args:
            x, y: Point de placement en mètres
            level: Nom du niveau
            name: Nom de la pièce
            number: Numéro de la pièce
            phase: Phase (optionnel)
        """
        result = await send_command("create_room", {
            "point": {"x": x, "y": y, "z": 0}, "level": level,
            "name": name, "number": number, "phase": phase
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_door(host_wall_id: int, x: float, y: float, level: str, family_type: Optional[str] = None) -> str:
        """Place une porte dans un mur hôte.

        Args:
            host_wall_id: ID du mur hôte
            x, y: Position en mètres
            level: Nom du niveau
            family_type: Type de famille porte
        """
        result = await send_command("create_door", {
            "host_wall_id": host_wall_id,
            "location_point": {"x": x, "y": y, "z": 0},
            "family_type": family_type, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_window(host_wall_id: int, x: float, y: float, level: str, sill_height: float = 0.9, family_type: Optional[str] = None) -> str:
        """Place une fenêtre dans un mur hôte.

        Args:
            host_wall_id: ID du mur hôte
            x, y: Position en mètres
            level: Nom du niveau
            sill_height: Hauteur de l'appui en mètres
            family_type: Type de famille fenêtre
        """
        result = await send_command("create_window", {
            "host_wall_id": host_wall_id,
            "location_point": {"x": x, "y": y, "z": 0},
            "family_type": family_type, "level": level, "sill_height": sill_height
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_family_instance(family_type_id: int, x: float, y: float, z: float = 0.0, level: Optional[str] = None, rotation: float = 0.0) -> str:
        """Place une instance de famille générique.

        Args:
            family_type_id: ID du FamilySymbol
            x, y, z: Point d'insertion en mètres
            level: Nom du niveau
            rotation: Angle de rotation en degrés
        """
        result = await send_command("create_family_instance", {
            "family_type_id": family_type_id,
            "insertion_point": {"x": x, "y": y, "z": z},
            "level": level, "rotation": rotation
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_topography(points: str) -> str:
        """Crée une surface topographique depuis une liste de points.

        Args:
            points: JSON array [{x,y,z}] en mètres
        """
        import json as _j
        result = await send_command("create_topography", {"points": _j.loads(points)})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_site_component(family_type_id: int, x: float, y: float, z: float = 0.0) -> str:
        """Place un composant site (arbre, mobilier extérieur).

        Args:
            family_type_id: ID du FamilySymbol
            x, y, z: Point d'insertion en mètres
        """
        result = await send_command("create_site_component", {
            "family_type_id": family_type_id,
            "insertion_point": {"x": x, "y": y, "z": z}
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_curtain_wall(
        start_x: float, start_y: float, end_x: float, end_y: float,
        level: str, height: float,
        wall_type: Optional[str] = None,
        u_grid_spacing: Optional[float] = None,
        v_grid_spacing: Optional[float] = None,
    ) -> str:
        """Crée un mur-rideau avec divisions de grille.

        Args:
            start_x, start_y, end_x, end_y: Points de départ/arrivée en mètres
            level: Nom du niveau
            height: Hauteur en mètres
            wall_type: Type de mur-rideau
            u_grid_spacing: Espacement horizontal de grille en mètres
            v_grid_spacing: Espacement vertical de grille en mètres
        """
        result = await send_command("create_curtain_wall", {
            "start": {"x": start_x, "y": start_y, "z": 0},
            "end": {"x": end_x, "y": end_y, "z": 0},
            "level": level, "height": height, "wall_type": wall_type,
            "u_grid_spacing": u_grid_spacing, "v_grid_spacing": v_grid_spacing
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

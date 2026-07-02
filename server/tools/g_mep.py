# Auteur : Morel Zeulieu
"""Groupe G — MEP (CVC, Plomberie, Électricité) (9 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_mep_elements(type: str = "duct") -> str:
        """Liste tous les éléments MEP d'un type donné.

        Args:
            type: duct | pipe | cable_tray | conduit | duct_fitting | pipe_fitting | equipment
        """
        result = await send_command("get_mep_elements", {"type": type})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_mep_systems() -> str:
        """Liste tous les systèmes MEP du projet (supply air, return air, domestic hot water, etc.)."""
        result = await send_command("get_mep_systems", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_duct(
        start_x: float, start_y: float, start_z: float,
        end_x: float, end_y: float, end_z: float,
        level: str, width: float = 0.3, height: float = 0.2,
        duct_type: Optional[str] = None, system_type: Optional[str] = None,
    ) -> str:
        """Crée un conduit de gaine CVC.

        Args:
            start_x/y/z, end_x/y/z: Points de départ et d'arrivée en mètres
            level: Nom du niveau
            width, height: Dimensions de la gaine en mètres
            duct_type, system_type: Types optionnels
        """
        result = await send_command("create_duct", {
            "start_point": {"x": start_x, "y": start_y, "z": start_z},
            "end_point": {"x": end_x, "y": end_y, "z": end_z},
            "duct_type": duct_type, "width": width, "height": height,
            "system_type": system_type, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_pipe(
        start_x: float, start_y: float, start_z: float,
        end_x: float, end_y: float, end_z: float,
        level: str, diameter: float = 0.05,
        pipe_type: Optional[str] = None, system_type: Optional[str] = None,
    ) -> str:
        """Crée une tuyauterie.

        Args:
            start_x/y/z, end_x/y/z: Points en mètres
            level: Nom du niveau
            diameter: Diamètre nominal en mètres
            pipe_type, system_type: Types optionnels
        """
        result = await send_command("create_pipe", {
            "start_point": {"x": start_x, "y": start_y, "z": start_z},
            "end_point": {"x": end_x, "y": end_y, "z": end_z},
            "pipe_type": pipe_type, "diameter": diameter,
            "system_type": system_type, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_cable_tray(
        start_x: float, start_y: float, start_z: float,
        end_x: float, end_y: float, end_z: float,
        level: str, width: float = 0.3,
        cable_tray_type: Optional[str] = None,
    ) -> str:
        """Crée un chemin de câbles électrique.

        Args:
            start_x/y/z, end_x/y/z: Points en mètres
            level: Nom du niveau
            width: Largeur du chemin en mètres
        """
        result = await send_command("create_cable_tray", {
            "start_point": {"x": start_x, "y": start_y, "z": start_z},
            "end_point": {"x": end_x, "y": end_y, "z": end_z},
            "cable_tray_type": cable_tray_type, "width": width, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_conduit(
        start_x: float, start_y: float, start_z: float,
        end_x: float, end_y: float, end_z: float,
        level: str, diameter: float = 0.032,
        conduit_type: Optional[str] = None,
    ) -> str:
        """Crée un conduit électrique.

        Args:
            start_x/y/z, end_x/y/z: Points en mètres
            level: Nom du niveau
            diameter: Diamètre en mètres
        """
        result = await send_command("create_conduit", {
            "start_point": {"x": start_x, "y": start_y, "z": start_z},
            "end_point": {"x": end_x, "y": end_y, "z": end_z},
            "conduit_type": conduit_type, "diameter": diameter, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_mep_connectors(element_id: int) -> str:
        """Retourne les connecteurs non connectés d'un élément MEP.
        Utile pour détecter les réseaux non raccordés (QA MEP).

        Args:
            element_id: ID de l'élément MEP
        """
        result = await send_command("get_mep_connectors", {"element_id": element_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_mep_disconnected_connectors() -> str:
        """Trouve tous les connecteurs MEP non raccordés dans le modèle entier.
        Rapport QA MEP global pour détecter les réseaux incomplets."""
        result = await send_command("get_mep_disconnected_connectors", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def calculate_mep_network(system_name: str) -> str:
        """Analyse un réseau MEP complet : longueur totale, nombre de raccords, composants.

        Args:
            system_name: Nom du système MEP à analyser
        """
        result = await send_command("calculate_mep_network", {"system_name": system_name})
        return json.dumps(result, ensure_ascii=False, indent=2)

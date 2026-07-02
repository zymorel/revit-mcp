# Auteur : Morel Zeulieu
"""Groupe D — Géoréférencement LoGeoRef (9 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def get_logeorf() -> str:
        """Lit et retourne tous les niveaux LoGeoRef (10 à 50) du projet Revit.
        Référence : Clemen & Görne (2019) — ISPRS Int. J. Geo-Inf. 8(3), 120."""
        result = await send_command("get_logeorf", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_logeorf_10() -> str:
        """LoGeoRef niveau 10 — Adresse géographique du site (ProjectInformation.Address)."""
        result = await send_command("get_logeorf_10", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_logeorf_20() -> str:
        """LoGeoRef niveau 20 — Localisation géodésique WGS84 (SiteLocation: lat, lon, altitude)."""
        result = await send_command("get_logeorf_20", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_logeorf_30() -> str:
        """LoGeoRef niveau 30 — Position du projet (ProjectPosition: EastWest, NorthSouth, Angle)."""
        result = await send_command("get_logeorf_30", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_logeorf_40() -> str:
        """LoGeoRef niveau 40 — Correspondance CRS explicite (EPSG, scale factor)."""
        result = await send_command("get_logeorf_40", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_logeorf_50() -> str:
        """LoGeoRef niveau 50 — Transformation rigide complète (BasePoint + SurveyPoint)."""
        result = await send_command("get_logeorf_50", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_logeorf_20(latitude_dd: float, longitude_dd: float, elevation_m: float = 0.0) -> str:
        """Met à jour la localisation géodésique WGS84 dans SiteLocation.

        Args:
            latitude_dd: Latitude en degrés décimaux
            longitude_dd: Longitude en degrés décimaux
            elevation_m: Altitude en mètres
        """
        result = await send_command("set_logeorf_20", {
            "latitude_dd": latitude_dd, "longitude_dd": longitude_dd, "elevation_m": elevation_m
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_logeorf_30(
        east_west_m: float, north_south_m: float,
        elevation_m: float = 0.0, angle_deg: float = 0.0
    ) -> str:
        """Met à jour la position projet (ProjectPosition).

        Args:
            east_west_m: Décalage Est-Ouest en mètres
            north_south_m: Décalage Nord-Sud en mètres
            elevation_m: Élévation en mètres
            angle_deg: Angle par rapport au nord en degrés
        """
        result = await send_command("set_logeorf_30", {
            "east_west_m": east_west_m, "north_south_m": north_south_m,
            "elevation_m": elevation_m, "angle_deg": angle_deg
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_survey_base_points() -> str:
        """Retourne les coordonnées du Point de Relevé (Survey Point) et du Point de Base (Base Point)."""
        result = await send_command("get_survey_base_points", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

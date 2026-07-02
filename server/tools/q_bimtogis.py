# Auteur : Morel Zeulieu
"""Groupe Q — Intégration BIMtoGIS / Supabase (4 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def push_elements_to_supabase(
        supabase_url: str, supabase_key: str,
        category: str = "Walls", level: Optional[str] = None,
    ) -> str:
        """Exporte les éléments Revit directement vers la table ifc_elements de Supabase (PostGIS).
        Pipeline : get_elements + get_element_geometry → GeoJSON → Supabase REST API.

        Args:
            supabase_url: URL du projet Supabase
            supabase_key: Clé API Supabase (anon ou service_role)
            category: Catégorie d'éléments à exporter
            level: Filtrer par niveau (optionnel)
        """
        result = await send_command("push_elements_to_supabase", {
            "supabase_url": supabase_url, "supabase_key": supabase_key,
            "category": category, "level": level
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def sync_model_to_bimtogis(bimtogis_url: str) -> str:
        """Déclenche une synchronisation complète du modèle vers le worker BIMtoGIS.
        Envoie get_model_info + get_elements (toutes catégories) au worker qui indexe dans Supabase + pgvector.

        Args:
            bimtogis_url: URL du worker BIMtoGIS (ex: http://localhost:8000)
        """
        result = await send_command("sync_model_to_bimtogis", {"bimtogis_url": bimtogis_url})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_bimtogis_status(bimtogis_url: str) -> str:
        """Vérifie l'état de la connexion avec le worker BIMtoGIS.

        Args:
            bimtogis_url: URL du worker BIMtoGIS
        """
        result = await send_command("get_bimtogis_status", {"bimtogis_url": bimtogis_url})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def validate_ids_via_bimtogis(ids_file_path: str, bimtogis_url: str) -> str:
        """Délègue la validation IDS complète côté IFC au worker BIMtoGIS (IfcTester Python).

        Args:
            ids_file_path: Chemin vers le fichier .ids
            bimtogis_url: URL du worker BIMtoGIS
        """
        result = await send_command("validate_ids_via_bimtogis", {
            "ids_file_path": ids_file_path, "bimtogis_url": bimtogis_url
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

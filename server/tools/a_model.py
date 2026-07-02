# Auteur : Morel Zeulieu
"""Groupe A — Modèle & Projet (7 tools)"""
import json


def register(mcp, send_command):

    @mcp.tool()
    async def ping_revit() -> str:
        """Vérifie que le add-in Revit est actif et répond. Premier test de connexion."""
        result = await send_command("ping_revit", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_model_info() -> str:
        """Retourne un rapport complet du modèle Revit actif incluant :
        - Identification : titre, chemin, GUID, version Revit, unités
        - Informations projet : nom, numéro, adresse, auteur, client, statut, date
        - Statistiques : nombre d'éléments, vues, feuilles, niveaux, phases, familles, matériaux
        - Niveaux : nom + élévation en mètres, triés par élévation
        - Phases : liste ordonnée des phases du projet
        - Vues par type : FloorPlan, CeilingPlan, Elevation, Section, 3D, Schedule, etc.
        - Feuilles : numéro + nom de chaque feuille
        - Catégories principales : top 20 des catégories par nombre d'instances
        - Familles chargées : regroupées par catégorie
        - Matériaux : liste de tous les matériaux définis
        Utilisez cet outil pour obtenir une vue d'ensemble du projet sans appels multiples."""
        result = await send_command("get_model_info", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_project_parameters() -> str:
        """Liste tous les paramètres de Project Information (nom, numéro, adresse, auteur, etc.)."""
        result = await send_command("get_project_parameters", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_warnings() -> str:
        """Retourne tous les avertissements Revit actifs du modèle avec description et éléments concernés."""
        result = await send_command("get_warnings", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_linked_files() -> str:
        """Liste tous les fichiers liés au modèle (RVT, DWG, IFC) avec leur chemin et statut."""
        result = await send_command("get_linked_files", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_model_units() -> str:
        """Retourne le système d'unités du projet (longueur, surface, angle)."""
        result = await send_command("get_model_units", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def set_project_info(field: str, value: str) -> str:
        """Modifie un champ de Project Information.

        Args:
            field: Champ à modifier (ProjectName, Number, Address, Author, BuildingName, ClientName, Status, IssueDate)
            value: Nouvelle valeur
        """
        result = await send_command("set_project_info", {"field": field, "value": value})
        return json.dumps(result, ensure_ascii=False, indent=2)

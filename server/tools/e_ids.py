# Auteur : Morel Zeulieu
"""Groupe E — Validation IDS / QA (7 tools)"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def validate_ids(ids_file_path: str) -> str:
        """Valide les éléments Revit contre un fichier IDS (Information Delivery Specification).
        Référence : buildingSMART IDS — ISO 21597.

        Args:
            ids_file_path: Chemin vers le fichier .ids (XML buildingSMART)
        """
        result = await send_command("validate_ids", {"ids_file_path": ids_file_path})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def validate_ids_from_string(ids_xml_content: str) -> str:
        """Valide les éléments Revit contre un contenu XML IDS fourni directement.

        Args:
            ids_xml_content: Contenu XML IDS complet (string)
        """
        result = await send_command("validate_ids_from_string", {"ids_xml_content": ids_xml_content})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_elements_missing_parameter(category: str, parameter_name: str) -> str:
        """Liste les éléments d'une catégorie qui n'ont pas un paramètre donné.
        Utile pour un QA rapide sans fichier IDS.

        Args:
            category: Catégorie Revit (ex: Walls)
            parameter_name: Nom du paramètre requis
        """
        result = await send_command("get_elements_missing_parameter", {
            "category": category, "parameter_name": parameter_name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_elements_with_empty_parameter(category: str, parameter_name: str) -> str:
        """Liste les éléments où le paramètre existe mais est vide.

        Args:
            category: Catégorie Revit
            parameter_name: Nom du paramètre à vérifier
        """
        result = await send_command("get_elements_with_empty_parameter", {
            "category": category, "parameter_name": parameter_name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def check_naming_conventions(category: str, pattern: str) -> str:
        """Vérifie les conventions de nommage sur une catégorie avec une expression régulière.

        Args:
            category: Catégorie Revit
            pattern: Expression régulière (ex: ^M_.*$ pour tous les noms commençant par M_)
        """
        result = await send_command("check_naming_conventions", {
            "category": category, "pattern": pattern
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_model_completeness_report() -> str:
        """Rapport de complétude global du modèle : paramètres vides, avertissements,
        catégories vides, niveaux sans éléments."""
        result = await send_command("get_model_completeness_report", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_ifc_mapping() -> str:
        """Retourne le mapping IFC de tous les éléments (IFC Export Class Name).
        Utile pour vérifier que l'export IFC sera correct."""
        result = await send_command("get_ifc_mapping", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

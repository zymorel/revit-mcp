# Auteur : Morel Zeulieu
"""Groupe R — bSDD (buildingSMART Data Dictionary) (5 tools)
API publique, pas d'authentification pour la lecture.
"""
import json
from typing import Optional


def register(mcp, send_command):

    @mcp.tool()
    async def bsdd_search_class(query: str, dictionary_uri: Optional[str] = None) -> str:
        """Recherche une classe dans le dictionnaire bSDD buildingSMART.
        API : https://api.bsdd.buildingsmart.org/api/SearchInDictionary/v1

        Args:
            query: Terme de recherche (ex: IfcWall, External wall, concrete)
            dictionary_uri: URI du dictionnaire (optionnel, recherche dans tous si absent)
        """
        result = await send_command("bsdd_search_class", {
            "query": query, "dictionary_uri": dictionary_uri
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def bsdd_get_class_properties(class_uri: str) -> str:
        """Retourne les propriétés d'une classe bSDD (Property Sets, types, valeurs attendues).
        API : https://api.bsdd.buildingsmart.org/api/Class/v1

        Args:
            class_uri: URI complète de la classe bSDD
        """
        result = await send_command("bsdd_get_class_properties", {"class_uri": class_uri})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def bsdd_list_dictionaries() -> str:
        """Liste tous les dictionnaires disponibles dans bSDD (108+ domaines : IFC, Uniclass, OmniClass, ETIM...).
        API : https://api.bsdd.buildingsmart.org/api/Dictionary/v1"""
        result = await send_command("bsdd_list_dictionaries", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def bsdd_apply_classification(element_id: int, class_uri: str, classification_name: str) -> str:
        """Écrit la classification bSDD sur un élément Revit (paramètres Classification Code et Name).

        Args:
            element_id: ID de l'élément Revit
            class_uri: URI de la classe bSDD
            classification_name: Nom lisible de la classification
        """
        result = await send_command("bsdd_apply_classification", {
            "element_id": element_id, "class_uri": class_uri, "classification_name": classification_name
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def bsdd_validate_element(element_id: int, class_uri: str) -> str:
        """Vérifie qu'un élément Revit possède toutes les propriétés requises par une classe bSDD.

        Args:
            element_id: ID de l'élément Revit
            class_uri: URI de la classe bSDD à valider
        """
        result = await send_command("bsdd_validate_element", {
            "element_id": element_id, "class_uri": class_uri
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

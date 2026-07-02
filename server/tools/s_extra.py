# Auteur : Morel Zeulieu
"""Groupe S — Outils complémentaires (QA/Audit, Annotation & Graphisme, Nomenclatures & Excel, Édition & Structure)."""
import json
from typing import Optional, List


def _clean(d: dict) -> dict:
    """Retire les clés à valeur None pour ne transmettre que les paramètres fournis."""
    return {k: v for k, v in d.items() if v is not None}


def register(mcp, send_command):

    # ----- QA / Audit -------------------------------------------------------
    @mcp.tool()
    async def check_model_health() -> str:
        """Rapport de santé du modèle : avertissements, imports CAO, groupes, options de
        conception, lignes de détail/modèle, pièces non placées, types de famille inutilisés,
        vues, feuilles, total d'éléments, et indicateurs (flags) à surveiller."""
        return json.dumps(await send_command("check_model_health", {}), ensure_ascii=False, indent=2)

    @mcp.tool()
    async def audit_families() -> str:
        """Audit des familles chargées : pour chaque famille → catégorie, nombre de types,
        nombre d'instances, éditable. Trié par usage. Indique les familles inutilisées."""
        return json.dumps(await send_command("audit_families", {}), ensure_ascii=False, indent=2)

    @mcp.tool()
    async def find_untagged_elements(category: str, active_view_only: bool = False) -> str:
        """Liste les éléments d'une catégorie qui n'ont PAS d'étiquette (tag).

        Args:
            category: Catégorie (ex: 'Doors', 'Rooms', 'Walls' ou 'OST_Doors').
            active_view_only: Si vrai, limite à la vue active (sinon tout le modèle).
        """
        return json.dumps(await send_command("find_untagged_elements",
                          {"category": category, "active_view_only": active_view_only}), ensure_ascii=False, indent=2)

    @mcp.tool()
    async def purge_unused(dry_run: bool = True) -> str:
        """Purge les types de famille inutilisés. Par défaut dry_run=True (aperçu sans
        suppression). Mettre dry_run=False pour supprimer réellement.

        Args:
            dry_run: True = aperçu des éléments purgeables ; False = suppression.
        """
        return json.dumps(await send_command("purge_unused", {"dry_run": dry_run}), ensure_ascii=False, indent=2)

    # ----- Annotation & Graphisme ------------------------------------------
    @mcp.tool()
    async def create_text_note(text: str, x: float = 0.0, y: float = 0.0, z: float = 0.0,
                               view_id: Optional[int] = None) -> str:
        """Crée une note de texte à un point donné (mètres) dans une vue.

        Args:
            text: Contenu de la note.
            x, y, z: Position en mètres.
            view_id: Vue cible (défaut : vue active).
        """
        return json.dumps(await send_command("create_text_note",
                          _clean({"text": text, "x": x, "y": y, "z": z, "view_id": view_id})),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def color_elements(element_ids: List[int], r: int = 255, g: int = 0, b: int = 0,
                             view_id: Optional[int] = None) -> str:
        """Colore des éléments (remplissage uni + lignes) dans une vue via remplacement graphique.

        Args:
            element_ids: Identifiants des éléments.
            r, g, b: Couleur RVB (0-255).
            view_id: Vue cible (défaut : vue active).
        """
        return json.dumps(await send_command("color_elements",
                          _clean({"element_ids": element_ids, "r": r, "g": g, "b": b, "view_id": view_id})),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def override_graphics(element_ids: List[int], r: Optional[int] = None, g: Optional[int] = None,
                                b: Optional[int] = None, transparency: Optional[int] = None,
                                halftone: Optional[bool] = None, reset: bool = False,
                                view_id: Optional[int] = None) -> str:
        """Remplace le graphisme d'éléments dans une vue : couleur, transparence (0-100),
        demi-teinte. reset=True réinitialise les remplacements.

        Args:
            element_ids: Identifiants des éléments.
            r, g, b: Couleur RVB optionnelle.
            transparency: Transparence 0-100.
            halftone: Demi-teinte on/off.
            reset: Réinitialise les remplacements.
            view_id: Vue cible (défaut : vue active).
        """
        return json.dumps(await send_command("override_graphics",
                          _clean({"element_ids": element_ids, "r": r, "g": g, "b": b,
                                  "transparency": transparency, "halftone": halftone,
                                  "reset": reset, "view_id": view_id})), ensure_ascii=False, indent=2)

    # ----- Nomenclatures & Excel -------------------------------------------
    @mcp.tool()
    async def create_schedule(category: str, name: Optional[str] = None,
                              fields: Optional[List[str]] = None) -> str:
        """Crée une vue de nomenclature pour une catégorie.

        Args:
            category: Catégorie (ex: 'Doors', 'Walls', 'Rooms').
            name: Nom de la nomenclature (optionnel).
            fields: Liste des champs à inclure (optionnel ; sinon 8 premiers disponibles).
        """
        return json.dumps(await send_command("create_schedule",
                          _clean({"category": category, "name": name, "fields": fields})),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_to_excel(category: str, file_path: str,
                              parameters: Optional[List[str]] = None) -> str:
        """Exporte les éléments d'une catégorie vers un fichier Excel (.xlsx).
        Colonnes : Id, Nom, Categorie, Famille, Type + paramètres demandés.

        Args:
            category: Catégorie à exporter.
            file_path: Chemin de sortie .xlsx.
            parameters: Noms de paramètres supplémentaires à inclure en colonnes.
        """
        return json.dumps(await send_command("export_to_excel",
                          _clean({"category": category, "file_path": file_path, "parameters": parameters})),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def import_from_excel(file_path: str, id_column: str = "Id") -> str:
        """Importe un fichier Excel (.xlsx) et applique les valeurs aux éléments. Chaque ligne
        est associée à un élément via la colonne identifiant ; chaque autre colonne met à jour
        le paramètre du même nom (la colonne 'Nom' renomme l'élément).

        Args:
            file_path: Chemin du .xlsx (en-têtes en 1ʳᵉ ligne).
            id_column: Nom de la colonne contenant l'Id Revit (défaut 'Id').
        """
        return json.dumps(await send_command("import_from_excel",
                          {"file_path": file_path, "id_column": id_column}), ensure_ascii=False, indent=2)

    # ----- Édition & Structure ---------------------------------------------
    @mcp.tool()
    async def create_array(element_id: int, count: int, dx: float = 0.0, dy: float = 0.0, dz: float = 0.0) -> str:
        """Réseau linéaire : copie un élément 'count' fois avec un décalage (mètres) à chaque pas.

        Args:
            element_id: Élément source.
            count: Nombre total d'éléments (>= 2).
            dx, dy, dz: Décalage entre copies, en mètres.
        """
        return json.dumps(await send_command("create_array",
                          {"element_id": element_id, "count": count, "dx": dx, "dy": dy, "dz": dz}),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def change_element_type(element_ids: List[int], type_id: Optional[int] = None,
                                  type_name: Optional[str] = None) -> str:
        """Change le type d'une liste d'éléments (par type_id ou par type_name).

        Args:
            element_ids: Éléments à modifier.
            type_id: Identifiant du type cible (prioritaire).
            type_name: Nom du type cible (si type_id absent).
        """
        return json.dumps(await send_command("change_element_type",
                          _clean({"element_ids": element_ids, "type_id": type_id, "type_name": type_name})),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def match_element_properties(source_id: int, target_ids: List[int]) -> str:
        """Applique le type et les paramètres d'instance inscriptibles d'un élément source à des cibles.

        Args:
            source_id: Élément modèle.
            target_ids: Éléments à aligner sur la source.
        """
        return json.dumps(await send_command("match_element_properties",
                          {"source_id": source_id, "target_ids": target_ids}), ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_compound_structure(type_id: int) -> str:
        """Retourne la structure composée (couches) d'un type de mur/sol/toit/plafond :
        fonction, matériau, épaisseur (m), et épaisseur totale.

        Args:
            type_id: Identifiant du type composé.
        """
        return json.dumps(await send_command("get_compound_structure", {"type_id": type_id}),
                          ensure_ascii=False, indent=2)

    @mcp.tool()
    async def section_box_from_selection(element_ids: List[int], padding_m: float = 0.5) -> str:
        """Active une boîte de coupe 3D englobant les éléments donnés (avec marge).

        Args:
            element_ids: Éléments à cadrer.
            padding_m: Marge autour, en mètres.
        """
        return json.dumps(await send_command("section_box_from_selection",
                          {"element_ids": element_ids, "padding_m": padding_m}), ensure_ascii=False, indent=2)

    @mcp.tool()
    async def measure_between_elements(element_id_1: int, element_id_2: int) -> str:
        """Mesure la distance 3D (mètres) entre deux éléments, avec les composantes dx/dy/dz.

        Args:
            element_id_1: Premier élément.
            element_id_2: Second élément.
        """
        return json.dumps(await send_command("measure_between_elements",
                          {"element_id_1": element_id_1, "element_id_2": element_id_2}),
                          ensure_ascii=False, indent=2)

# Auteur : Morel Zeulieu
"""Groupe O — Export & Interopérabilité (8 tools)"""
import json
from typing import Optional, List


def register(mcp, send_command):

    @mcp.tool()
    async def export_ifc(output_path: str, ifc_version: str = "IFC4",
                         export_base_quantities: bool = True,
                         georeference: bool = True, coordinate_base: str = "internal",
                         epsg_code: Optional[str] = None, crs_name: Optional[str] = None,
                         crs_datum: Optional[str] = None, crs_desc: Optional[str] = None,
                         export_revit_psets: bool = True, export_common_psets: bool = True,
                         split_by_level: bool = False) -> str:
        """Exporte le modèle en IFC (2x3 ou IFC4), **géoréférencé par défaut**.

        Args:
            output_path: Chemin du fichier IFC de sortie (l'extension .ifc est gérée)
            ifc_version: IFC2x3 ou IFC4
            export_base_quantities: Inclure les quantités de base
            georeference: Géoréférencer l'export (sinon origine interne)
            coordinate_base: internal (défaut, recommandé GIS : géométrie près de 0 + décalage dans IfcMapConversion) | shared | survey | project
            epsg_code: Code EPSG du CRS projeté, ex "EPSG:2154" → écrit IfcProjectedCRS + IfcMapConversion
            crs_name: Nom du CRS, ex "RGF93 / Lambert-93"
            crs_datum: Datum géodésique, ex "RGF93"
            crs_desc: Description du CRS projeté
            export_revit_psets: Exporter les jeux de propriétés Revit
            export_common_psets: Exporter les Pset_ IFC communs
            split_by_level: (réservé)
        """
        params = {
            "output_path": output_path, "ifc_version": ifc_version,
            "export_base_quantities": export_base_quantities,
            "georeference": georeference, "coordinate_base": coordinate_base,
            "epsg_code": epsg_code, "crs_name": crs_name,
            "crs_datum": crs_datum, "crs_desc": crs_desc,
            "export_revit_psets": export_revit_psets, "export_common_psets": export_common_psets,
            "split_by_level": split_by_level,
        }
        params = {k: v for k, v in params.items() if v is not None}
        result = await send_command("export_ifc", params)
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_nwc(view_3d_id: int, output_path: str, export_scope: str = "Model") -> str:
        """Exporte une vue 3D en NWC (Navisworks Cache).

        Args:
            view_3d_id: ID de la vue 3D
            output_path: Chemin du fichier NWC
            export_scope: Model | View
        """
        result = await send_command("export_nwc", {
            "view_3d_id": view_3d_id, "output_path": output_path, "export_scope": export_scope
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_dwg(view_id: int, output_path: str, dwg_version: str = "R2018") -> str:
        """Exporte une vue Revit en DWG.

        Args:
            view_id: ID de la vue
            output_path: Chemin du fichier DWG
            dwg_version: Version AutoCAD cible (R2018, R2013, R2010...)
        """
        result = await send_command("export_dwg", {
            "view_id": view_id, "output_path": output_path, "dwg_version": dwg_version
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_pdf(sheet_ids: str, output_path: str, page_size: str = "A1") -> str:
        """Imprime des feuilles Revit en PDF.

        Args:
            sheet_ids: JSON array d'IDs de feuilles
            output_path: Chemin du PDF de sortie
            page_size: Format de page (A4, A3, A2, A1, A0)
        """
        import json as _j
        result = await send_command("export_pdf", {
            "sheet_ids": _j.loads(sheet_ids), "output_path": output_path, "page_size": page_size
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_schedule_to_csv(schedule_id: int, output_path: str) -> str:
        """Exporte un tableau de données Revit (ViewSchedule) en CSV.

        Args:
            schedule_id: ID du tableau Revit
            output_path: Chemin du fichier CSV
        """
        result = await send_command("export_schedule_to_csv", {
            "schedule_id": schedule_id, "output_path": output_path
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_schedule_to_json(schedule_id: int) -> str:
        """Exporte un tableau Revit en JSON pour alimentation de Power BI, Supabase, etc.

        Args:
            schedule_id: ID du tableau Revit
        """
        result = await send_command("export_schedule_to_json", {"schedule_id": schedule_id})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_cobie(output_path: str, cobie_version: str = "COBie2") -> str:
        """Génère un export COBie pour l'asset management.
        Référence : buildingSMART COBie standard.

        Args:
            output_path: Chemin du fichier COBie de sortie
            cobie_version: Version COBie
        """
        result = await send_command("export_cobie", {
            "output_path": output_path, "cobie_version": cobie_version
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def import_csv_to_parameters(csv_path: str, id_column: str, parameter_mappings: str) -> str:
        """Importe un CSV pour mettre à jour des paramètres Revit en masse.

        Args:
            csv_path: Chemin vers le fichier CSV
            id_column: Nom de la colonne contenant les IDs Revit
            parameter_mappings: JSON objet {colonne_csv: nom_parametre_revit}
        """
        import json as _j
        result = await send_command("import_csv_to_parameters", {
            "csv_path": csv_path, "id_column": id_column,
            "parameter_mappings": _j.loads(parameter_mappings)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

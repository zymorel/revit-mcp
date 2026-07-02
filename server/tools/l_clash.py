# Auteur : Morel Zeulieu
"""Groupe L — Coordination & Clash Detection (6 tools)"""
import json
from typing import Optional, List


def register(mcp, send_command):

    @mcp.tool()
    async def run_interference_check(set_a: str, set_b: str) -> str:
        """Lance une vérification d'interférences entre deux ensembles de catégories.

        Args:
            set_a: JSON array de catégories (ex: ["Walls", "Structural Columns"])
            set_b: JSON array de catégories (ex: ["Ducts", "Pipes"])
        """
        import json as _j
        result = await send_command("run_interference_check", {
            "set_a": _j.loads(set_a), "set_b": _j.loads(set_b)
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def run_interference_check_all_disciplines() -> str:
        """Lance un clash check exhaustif entre Architecture, Structure et MEP.
        Rapport groupé par paire de disciplines (ARCH-STRUCT, ARCH-MEP, STRUCT-MEP)."""
        result = await send_command("run_interference_check_all_disciplines", {})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def export_clash_report_json(output_path: str) -> str:
        """Exporte le rapport de clash en JSON sur disque.

        Args:
            output_path: Chemin du fichier JSON de sortie
        """
        result = await send_command("export_clash_report_json", {"output_path": output_path})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def get_bcf_issues(bcf_file_path: str) -> str:
        """Importe et liste les issues BCF depuis un fichier .bcf.
        Référence : buildingSMART BCF 3.0.

        Args:
            bcf_file_path: Chemin vers le fichier .bcf
        """
        result = await send_command("get_bcf_issues", {"bcf_file_path": bcf_file_path})
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def create_bcf_issue(title: str, description: str, element_ids: str, priority: str = "Normal") -> str:
        """Crée une nouvelle issue BCF sur un ou plusieurs éléments.

        Args:
            title: Titre de l'issue
            description: Description détaillée
            element_ids: JSON array d'IDs d'éléments concernés
            priority: Normal | High | Critical
        """
        import json as _j
        result = await send_command("create_bcf_issue", {
            "title": title, "description": description,
            "element_ids": _j.loads(element_ids), "priority": priority
        })
        return json.dumps(result, ensure_ascii=False, indent=2)

    @mcp.tool()
    async def highlight_clash_elements(clash_ids: str) -> str:
        """Surligne les éléments en clash dans la vue active pour navigation rapide.

        Args:
            clash_ids: JSON array de paires [{element_a_id, element_b_id}]
        """
        import json as _j
        result = await send_command("highlight_clash_elements", {"clash_ids": _j.loads(clash_ids)})
        return json.dumps(result, ensure_ascii=False, indent=2)

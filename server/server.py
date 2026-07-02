# Auteur : Morel Zeulieu
"""
server.py — MCP Server Python pour revit-mcp (FastMCP / stdio)
Pont entre Claude Desktop et le add-in Revit C# via WebSocket localhost:8765

Usage :
    python server.py
    MCP_REVIT_MODE=mock python server.py  # mode développement sans Revit
"""
__author__ = "Morel Zeulieu"

import json
import sys
from mcp.server.fastmcp import FastMCP
from ws_client import send_command

# Import des modules d'outils
from tools.a_model    import register as reg_a
from tools.b_elements import register as reg_b
from tools.c_geojson  import register as reg_c
from tools.d_logeorf  import register as reg_d
from tools.e_ids      import register as reg_e
from tools.f_create   import register as reg_f
from tools.g_mep      import register as reg_g
from tools.h_structure import register as reg_h
from tools.i_views    import register as reg_i
from tools.j_families import register as reg_j
from tools.k_spaces   import register as reg_k
from tools.l_clash    import register as reg_l
from tools.m_worksets import register as reg_m
from tools.n_phases   import register as reg_n
from tools.o_export   import register as reg_o
from tools.p_dyncode  import register as reg_p
from tools.q_bimtogis import register as reg_q
from tools.r_bsdd     import register as reg_r
from tools.s_extra    import register as reg_s

mcp = FastMCP("revit-mcp")

# Enregistrement de tous les groupes d'outils
for register in [reg_a, reg_b, reg_c, reg_d, reg_e, reg_f, reg_g, reg_h,
                 reg_i, reg_j, reg_k, reg_l, reg_m, reg_n, reg_o, reg_p, reg_q, reg_r,
                 reg_s]:
    register(mcp, send_command)

if __name__ == "__main__":
    mcp.run()

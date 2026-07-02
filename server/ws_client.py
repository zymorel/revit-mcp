# Auteur : Morel Zeulieu
"""
ws_client.py — Helper WebSocket pour communiquer avec le add-in Revit.
Expose send_command(command, params) -> dict
"""
import asyncio
import json
import os
import uuid
import websockets
from websockets.exceptions import ConnectionClosed

WS_URL = os.environ.get("REVIT_WS_URL", "ws://localhost:8765")
WS_TIMEOUT = float(os.environ.get("REVIT_WS_TIMEOUT", "30"))
MOCK_MODE = os.environ.get("MCP_REVIT_MODE", "").lower() == "mock"

# Données mock pour le mode développement sans Revit
MOCK_DATA = {
    "ping_revit":     {"status": "ok", "version": "Revit 2027 (MOCK)", "addin": "v1.0"},
    "get_model_info": {
        "title": "ProjetTest.rvt",
        "path": "C:\\temp\\ProjetTest.rvt",
        "revit_version": "2027",
        "element_count": 1234,
        "is_workshared": False,
        "project_info": {"name": "Projet Test MCP", "number": "2026-001"}
    },
    "get_elements": {"count": 3, "elements": [
        {"id": 100, "name": "Mur de base", "category": "Walls", "level": "Niveau 0"},
        {"id": 101, "name": "Mur extérieur", "category": "Walls", "level": "Niveau 0"},
        {"id": 102, "name": "Mur intérieur", "category": "Walls", "level": "Niveau 1"},
    ]},
    "export_geojson": {
        "geojson": '{"type":"FeatureCollection","features":[]}',
        "feature_count": 0
    },
}


async def send_command(command: str, params: dict) -> dict:
    """Envoie une commande au add-in Revit via WebSocket. Retourne le résultat."""
    if MOCK_MODE:
        return MOCK_DATA.get(command, {"status": "ok", "mock": True, "command": command})

    request = {"id": str(uuid.uuid4()), "command": command, "params": params}
    message = json.dumps(request, ensure_ascii=False)

    try:
        async with websockets.connect(WS_URL, open_timeout=10) as ws:
            await ws.send(message)
            raw = await asyncio.wait_for(ws.recv(), timeout=WS_TIMEOUT)
            response = json.loads(raw)

            if response.get("status") == "error":
                raise RuntimeError(f"Revit error: {response.get('message', 'Unknown error')}")

            return response.get("result", response)

    except ConnectionClosed as e:
        raise ConnectionError(f"Connexion WebSocket fermée: {e}") from e
    except asyncio.TimeoutError:
        raise TimeoutError(f"Timeout ({WS_TIMEOUT}s) — Revit n'a pas répondu pour '{command}'")
    except OSError as e:
        raise ConnectionError(
            f"Impossible de joindre Revit sur {WS_URL}. "
            "Vérifier que Revit 2027 est ouvert et que le add-in RevitMCPAddin est chargé."
        ) from e

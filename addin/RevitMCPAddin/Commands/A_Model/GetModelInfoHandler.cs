// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class GetModelInfoHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var pi = doc.ProjectInformation;

            // ── Comptage général ────────────────────────────────────────────
            var allInstances = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements();

            var elementCount = allInstances.Count;

            // ── Catégories principales (top 20 par nombre) ──────────────────
            var byCategory = allInstances
                .Where(e => e.Category != null)
                .GroupBy(e => e.Category.Name)
                .Select(g => new { category = g.Key, count = g.Count() })
                .OrderByDescending(x => x.count)
                .Take(20)
                .ToList();

            // ── Vues (hors templates) groupées par type ──────────────────────
            var allViews = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate)
                .ToList();

            var viewsByType = allViews
                .GroupBy(v => v.ViewType.ToString())
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(v => v.Name).OrderBy(n => n).ToList()
                );

            // ── Feuilles ─────────────────────────────────────────────────────
            var sheets = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .Select(s => new { number = s.SheetNumber, name = s.Name })
                .OrderBy(s => s.number)
                .ToList();

            // ── Niveaux ──────────────────────────────────────────────────────
            var levels = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .OrderBy(l => l.Elevation)
                .Select(l => new
                {
                    name      = l.Name,
                    elevation = Math.Round(l.Elevation * 0.3048, 3) // feet → metres
                })
                .ToList();

            // ── Phases ───────────────────────────────────────────────────────
            var phases = doc.Phases
                .Cast<Phase>()
                .Select((p, i) => new { sequence = i + 1, name = p.Name })
                .ToList();

            // ── Familles chargées (classes système exclues) ──────────────────
            var families = new FilteredElementCollector(doc)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Where(f => !f.IsInPlace)
                .GroupBy(f => f.FamilyCategory?.Name ?? "Sans catégorie")
                .ToDictionary(g => g.Key, g => g.Select(f => f.Name).OrderBy(n => n).ToList());

            // ── Matériaux ────────────────────────────────────────────────────
            var materials = new FilteredElementCollector(doc)
                .OfClass(typeof(Material))
                .Cast<Material>()
                .Select(m => m.Name)
                .OrderBy(n => n)
                .ToList();

            // ── Unités ───────────────────────────────────────────────────────
            string units;
            try
            {
                units = doc.GetUnits()
                           .GetFormatOptions(SpecTypeId.Length)
                           .GetUnitTypeId().TypeId;
            }
            catch
            {
                units = "unknown";
            }

            return Task.FromResult<object>(new
            {
                // ── Identification ───────────────────────────────────────────
                title         = doc.Title,
                path          = doc.PathName,
                guid          = pi?.UniqueId,
                revit_version = doc.Application.VersionNumber,
                units,

                // ── Informations projet ──────────────────────────────────────
                project_info = new
                {
                    name          = pi?.Name,
                    number        = pi?.Number,
                    address       = pi?.Address,
                    author        = pi?.Author,
                    client_name   = pi?.ClientName,
                    status        = pi?.Status,
                    issue_date    = pi?.IssueDate,
                    building_name = pi?.BuildingName,
                    org_name      = pi?.OrganizationName,
                },

                // ── Statistiques ─────────────────────────────────────────────
                statistics = new
                {
                    element_count  = elementCount,
                    view_count     = allViews.Count,
                    sheet_count    = sheets.Count,
                    level_count    = levels.Count,
                    phase_count    = phases.Count,
                    family_count   = families.Values.Sum(l => l.Count),
                    material_count = materials.Count,
                    is_workshared  = doc.IsWorkshared,
                    is_central     = doc.IsWorkshared && !doc.IsDetached,
                },

                // ── Niveaux ──────────────────────────────────────────────────
                levels,

                // ── Phases ───────────────────────────────────────────────────
                phases,

                // ── Vues par type ─────────────────────────────────────────────
                views_by_type = viewsByType,

                // ── Feuilles ─────────────────────────────────────────────────
                sheets,

                // ── Catégories principales ────────────────────────────────────
                top_categories = byCategory,

                // ── Familles chargées ─────────────────────────────────────────
                families_by_category = families,

                // ── Matériaux ─────────────────────────────────────────────────
                materials,
            });
        }
    }
}

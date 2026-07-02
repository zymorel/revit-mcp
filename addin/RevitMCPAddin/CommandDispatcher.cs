// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using RevitMCPAddin.Commands.A_Model;
using RevitMCPAddin.Commands.B_Elements;
using RevitMCPAddin.Commands.C_GeoJson;
using RevitMCPAddin.Commands.D_LoGeoRef;
using RevitMCPAddin.Commands.E_IDS;
using RevitMCPAddin.Commands.F_Create;
using RevitMCPAddin.Commands.G_MEP;
using RevitMCPAddin.Commands.H_Structure;
using RevitMCPAddin.Commands.I_Views;
using RevitMCPAddin.Commands.J_Families;
using RevitMCPAddin.Commands.K_Spaces;
using RevitMCPAddin.Commands.L_Clash;
using RevitMCPAddin.Commands.M_Worksets;
using RevitMCPAddin.Commands.N_Phases;
using RevitMCPAddin.Commands.O_Export;
using RevitMCPAddin.Commands.P_DynCode;
using RevitMCPAddin.Commands.Q_BIMtoGIS;
using RevitMCPAddin.Commands.R_bSDD;
using RevitMCPAddin.Commands.S_Extra;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin
{
    public class CommandDispatcher
    {
        private readonly Dictionary<string, ICommandHandler> _handlers;

        public CommandDispatcher()
        {
            _handlers = new Dictionary<string, ICommandHandler>(StringComparer.OrdinalIgnoreCase)
            {
                // Groupe A — Modèle & Projet
                { "ping_revit",               new PingRevitHandler() },
                { "get_model_info",           new GetModelInfoHandler() },
                { "get_project_parameters",   new GetProjectParametersHandler() },
                { "get_warnings",             new GetWarningsHandler() },
                { "get_linked_files",         new GetLinkedFilesHandler() },
                { "get_model_units",          new GetModelUnitsHandler() },
                { "set_project_info",         new SetProjectInfoHandler() },

                // Groupe B — Éléments & Paramètres
                { "get_elements",                    new GetElementsHandler() },
                { "get_element_by_id",               new GetElementByIdHandler() },
                { "get_element_parameters",          new GetElementParametersHandler() },
                { "set_element_parameter",           new SetElementParameterHandler() },
                { "set_element_parameters_bulk",     new SetElementParametersBulkHandler() },
                { "get_element_geometry",            new GetElementGeometryHandler() },
                { "get_selected_elements",           new GetSelectedElementsHandler() },
                { "select_elements_by_ids",          new SelectElementsByIdsHandler() },
                { "delete_elements",                 new DeleteElementsHandler() },
                { "move_element",                    new MoveElementHandler() },
                { "copy_element",                    new CopyElementHandler() },
                { "mirror_element",                  new MirrorElementHandler() },
                { "rotate_element",                  new RotateElementHandler() },
                { "get_element_count_by_category",   new GetElementCountByCategoryHandler() },

                // Groupe C — Géométrie & GIS
                { "export_geojson",          new ExportGeoJsonHandler() },
                { "export_geojson_to_file",  new ExportGeoJsonToFileHandler() },
                { "get_bounding_boxes",      new GetBoundingBoxesHandler() },
                { "get_floor_plan_geometry", new GetFloorPlanGeometryHandler() },
                { "convert_coordinates",     new ConvertCoordinatesHandler() },

                // Groupe D — LoGeoRef
                { "get_logeorf",            new GetLoGeoRefHandler() },
                { "get_logeorf_10",         new GetLoGeoRef10Handler() },
                { "get_logeorf_20",         new GetLoGeoRef20Handler() },
                { "get_logeorf_30",         new GetLoGeoRef30Handler() },
                { "get_logeorf_40",         new GetLoGeoRef40Handler() },
                { "get_logeorf_50",         new GetLoGeoRef50Handler() },
                { "set_logeorf_20",         new SetLoGeoRef20Handler() },
                { "set_logeorf_30",         new SetLoGeoRef30Handler() },
                { "get_survey_base_points", new GetSurveyBasePointsHandler() },

                // Groupe E — IDS / QA
                { "validate_ids",                      new ValidateIdsHandler() },
                { "validate_ids_from_string",          new ValidateIdsFromStringHandler() },
                { "get_elements_missing_parameter",    new GetElementsMissingParameterHandler() },
                { "get_elements_with_empty_parameter", new GetElementsWithEmptyParameterHandler() },
                { "check_naming_conventions",          new CheckNamingConventionsHandler() },
                { "get_model_completeness_report",     new GetModelCompletenessReportHandler() },
                { "get_ifc_mapping",                   new GetIfcMappingHandler() },

                // Groupe F — Création d'éléments
                { "create_wall",             new CreateWallHandler() },
                { "create_floor",            new CreateFloorHandler() },
                { "create_roof",             new CreateRoofHandler() },
                { "create_column",           new CreateColumnHandler() },
                { "create_beam",             new CreateBeamHandler() },
                { "create_level",            new CreateLevelHandler() },
                { "create_grid",             new CreateGridHandler() },
                { "create_room",             new CreateRoomHandler() },
                { "create_door",             new CreateDoorHandler() },
                { "create_window",           new CreateWindowHandler() },
                { "create_family_instance",  new CreateFamilyInstanceHandler() },
                { "create_topography",       new CreateTopographyHandler() },
                { "create_site_component",   new CreateSiteComponentHandler() },
                { "create_curtain_wall",     new CreateCurtainWallHandler() },

                // Groupe G — MEP
                { "get_mep_elements",                 new GetMepElementsHandler() },
                { "get_mep_systems",                  new GetMepSystemsHandler() },
                { "create_duct",                      new CreateDuctHandler() },
                { "create_pipe",                      new CreatePipeHandler() },
                { "create_cable_tray",                new CreateCableTrayHandler() },
                { "create_conduit",                   new CreateConduitHandler() },
                { "get_mep_connectors",               new GetMepConnectorsHandler() },
                { "get_mep_disconnected_connectors",  new GetMepDisconnectedConnectorsHandler() },
                { "calculate_mep_network",            new CalculateMepNetworkHandler() },

                // Groupe H — Structure
                { "get_structural_elements",       new GetStructuralElementsHandler() },
                { "get_structural_materials",      new GetStructuralMaterialsHandler() },
                { "get_analytical_model",          new GetAnalyticalModelHandler() },
                { "get_reinforcement",             new GetReinforcementHandler() },
                { "validate_structural_warnings",  new ValidateStructuralWarningsHandler() },

                // Groupe I — Vues, Feuilles
                { "get_views",                 new GetViewsHandler() },
                { "get_active_view",           new GetActiveViewHandler() },
                { "set_active_view",           new SetActiveViewHandler() },
                { "get_sheets",                new GetSheetsHandler() },
                { "create_floor_plan_view",    new CreateFloorPlanViewHandler() },
                { "create_section_view",       new CreateSectionViewHandler() },
                { "create_3d_view",            new Create3dViewHandler() },
                { "create_sheet",              new CreateSheetHandler() },
                { "add_view_to_sheet",         new AddViewToSheetHandler() },
                { "export_view_to_image",      new ExportViewToImageHandler() },
                { "hide_elements_in_view",     new HideElementsInViewHandler() },
                { "isolate_elements_in_view",  new IsolateElementsInViewHandler() },
                { "apply_view_template",       new ApplyViewTemplateHandler() },
                { "link_dwg_and_activate_view", new LinkDwgAndActivateViewHandler() },

                // Groupe J — Familles & Types
                { "get_families",              new GetFamiliesHandler() },
                { "get_family_types",          new GetFamilyTypesHandler() },
                { "get_system_families",       new GetSystemFamiliesHandler() },
                { "load_family",               new LoadFamilyHandler() },
                { "get_family_type_parameters", new GetFamilyTypeParametersHandler() },
                { "create_family_type",        new CreateFamilyTypeHandler() },

                // Groupe K — Espaces & Pièces
                { "get_rooms",                  new GetRoomsHandler() },
                { "get_room_by_point",          new GetRoomByPointHandler() },
                { "get_areas",                  new GetAreasHandler() },
                { "get_spaces",                 new GetSpacesHandler() },
                { "get_room_separation_lines",  new GetRoomSeparationLinesHandler() },
                { "check_room_compliance",      new CheckRoomComplianceHandler() },
                { "get_room_tags",              new GetRoomTagsHandler() },
                { "create_room_tags",           new CreateRoomTagsHandler() },

                // Groupe L — Coordination & Clash
                { "run_interference_check",                    new RunInterferenceCheckHandler() },
                { "run_interference_check_all_disciplines",    new RunInterferenceCheckAllDisciplinesHandler() },
                { "export_clash_report_json",                  new ExportClashReportJsonHandler() },
                { "get_bcf_issues",                            new GetBcfIssuesHandler() },
                { "create_bcf_issue",                          new CreateBcfIssueHandler() },
                { "highlight_clash_elements",                  new HighlightClashElementsHandler() },

                // Groupe M — Worksets
                { "get_worksets",            new GetWorksetsHandler() },
                { "get_element_workset",     new GetElementWorksetHandler() },
                { "move_to_workset",         new MoveToWorksetHandler() },
                { "create_workset",          new CreateWorksetHandler() },
                { "get_worksharing_status",  new GetWorksharingStatusHandler() },
                { "get_borrowed_elements",   new GetBorrowedElementsHandler() },

                // Groupe N — Phases & 4D
                { "get_phases",             new GetPhasesHandler() },
                { "get_elements_by_phase",  new GetElementsByPhaseHandler() },
                { "set_element_phase",      new SetElementPhaseHandler() },
                { "create_phase",           new CreatePhaseHandler() },
                { "get_4d_timeline",        new Get4dTimelineHandler() },

                // Groupe O — Export & Interopérabilité
                { "export_ifc",                 new ExportIfcHandler() },
                { "export_nwc",                 new ExportNwcHandler() },
                { "export_dwg",                 new ExportDwgHandler() },
                { "export_pdf",                 new ExportPdfHandler() },
                { "export_schedule_to_csv",     new ExportScheduleToCsvHandler() },
                { "export_schedule_to_json",    new ExportScheduleToJsonHandler() },
                { "export_cobie",               new ExportCobieHandler() },
                { "import_csv_to_parameters",   new ImportCsvToParametersHandler() },

                // Groupe P — Code dynamique
                { "execute_dynamo_script",  new ExecuteDynamoScriptHandler() },
                { "execute_csharp_snippet", new ExecuteCsharpSnippetHandler() },
                { "execute_revit_command",  new ExecuteRevitCommandHandler() },
                { "get_available_commands", new GetAvailableCommandsHandler() },

                // Groupe Q — BIMtoGIS / Supabase
                { "push_elements_to_supabase",  new PushElementsToSupabaseHandler() },
                { "sync_model_to_bimtogis",     new SyncModelToBimtoGisHandler() },
                { "get_bimtogis_status",        new GetBimtoGisStatusHandler() },
                { "validate_ids_via_bimtogis",  new ValidateIdsViaBimtoGisHandler() },

                // Groupe R — bSDD
                { "bsdd_search_class",           new BsddSearchClassHandler() },
                { "bsdd_get_class_properties",   new BsddGetClassPropertiesHandler() },
                { "bsdd_list_dictionaries",      new BsddListDictionariesHandler() },
                { "bsdd_apply_classification",   new BsddApplyClassificationHandler() },
                { "bsdd_validate_element",       new BsddValidateElementHandler() },

                // Groupe S — Outils complémentaires (QA, annotation, nomenclatures, édition)
                { "check_model_health",        new CheckModelHealthHandler() },
                { "audit_families",            new AuditFamiliesHandler() },
                { "find_untagged_elements",    new FindUntaggedElementsHandler() },
                { "purge_unused",              new PurgeUnusedHandler() },
                { "create_text_note",          new CreateTextNoteHandler() },
                { "color_elements",            new ColorElementsHandler() },
                { "override_graphics",         new OverrideGraphicsHandler() },
                { "create_schedule",           new CreateScheduleHandler() },
                { "export_to_excel",           new ExportToExcelHandler() },
                { "import_from_excel",         new ImportFromExcelHandler() },
                { "create_array",              new CreateArrayHandler() },
                { "change_element_type",       new ChangeElementTypeHandler() },
                { "match_element_properties",  new MatchElementPropertiesHandler() },
                { "get_compound_structure",    new GetCompoundStructureHandler() },
                { "section_box_from_selection", new SectionBoxFromSelectionHandler() },
                { "measure_between_elements",  new MeasureBetweenElementsHandler() },
            };
        }

        public bool TryGetHandler(string command, out ICommandHandler handler)
            => _handlers.TryGetValue(command, out handler);

        public IEnumerable<string> GetRegisteredCommands() => _handlers.Keys;
    }
}

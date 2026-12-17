using TeoCalc.Core.Catalog;

namespace TeoCalc.ReferenceEmulator;
/// <summary>Engine id → reference source folder, WinForms type, and KML layout file.</summary>
internal readonly record struct ReferenceEngineBinding(
  string SourceFolderId,
  Type FormType,
  string KmlFileName);

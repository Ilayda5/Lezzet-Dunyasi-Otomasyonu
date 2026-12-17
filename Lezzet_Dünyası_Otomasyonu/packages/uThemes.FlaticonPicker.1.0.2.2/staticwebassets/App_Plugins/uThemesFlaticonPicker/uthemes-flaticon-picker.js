const e = [
  {
    name: "uThemes Flaticon Picker Client Entrypoint",
    alias: "uThemes.FlaticonPicker.Client.Entrypoint",
    type: "backofficeEntryPoint",
    js: () => import("./entrypoint-Cf2HPtnL.js")
  }
], i = [
  {
    type: "propertyEditorUi",
    alias: "uThemes.PropertyEditorUi.FlatIconPicker",
    name: "uThemes FlatIcon Picker",
    element: () => import("./flaticon-picker.element-Ciz_OXqI.js"),
    // Vite will code-split this
    meta: {
      label: "uThemes Flaticon Picker",
      icon: "icon-autofill",
      group: "pickers",
      propertyEditorSchemaAlias: "Umbraco.Plain.String"
      // stores just the class name
    }
  },
  // Modal (the popup dialog)
  {
    type: "modal",
    alias: "uThemes.Modal.FlaticonPicker",
    name: "Flaticon Icon Picker Modal",
    js: () => import("./flaticon-picker-modal.element-BS6fFPfV.js")
  },
  // BACKOFFICE ENTRY POINT � Loads CSS + Font at Startup (Replaces 'stylesheet')
  {
    type: "backofficeEntryPoint",
    alias: "uThemes.BackofficeEntryPoint.FlaticonLoader",
    name: "Flaticon Font Loader",
    js: () => import("./inject-fonts-CIsV8QgH.js")
    // New file (Step 2)
  }
], t = [
  ...e,
  ...i
];
export {
  t as manifests
};
//# sourceMappingURL=uthemes-flaticon-picker.js.map

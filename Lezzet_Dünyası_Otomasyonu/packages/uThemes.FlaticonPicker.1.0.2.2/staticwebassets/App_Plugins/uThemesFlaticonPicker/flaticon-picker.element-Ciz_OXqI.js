import { x as l, r as v, f as h, i as m, n as f, t as _ } from "./flaticon-DoABHAFr.js";
import { UmbLitElement as b } from "@umbraco-cms/backoffice/lit-element";
import { UmbModalToken as y, umbOpenModal as E } from "@umbraco-cms/backoffice/modal";
import { UmbChangeEvent as g } from "@umbraco-cms/backoffice/event";
const x = new y("uThemes.Modal.FlaticonPicker", {
  modal: {
    type: "sidebar",
    size: "medium"
  }
});
var k = Object.defineProperty, C = Object.getOwnPropertyDescriptor, u = (e) => {
  throw TypeError(e);
}, p = (e, t, a, n) => {
  for (var o = n > 1 ? void 0 : n ? C(t, a) : t, r = e.length - 1, s; r >= 0; r--)
    (s = e[r]) && (o = (n ? s(t, a, o) : s(o)) || o);
  return n && o && k(t, a, o), o;
}, w = (e, t, a) => t.has(e) || u("Cannot " + a), M = (e, t, a) => t.has(e) ? u("Cannot add the same private member more than once") : t instanceof WeakSet ? t.add(e) : t.set(e, a), O = (e, t, a) => (w(e, t, "access private method"), a), c, d;
let i = class extends b {
  constructor() {
    super(...arguments), M(this, c), this.value = "";
  }
  //private async _openModal() {
  //    const returnedValue = await umbOpenModal(this, UTHEMES_FLATICON_MODAL_TOKEN, {
  //        data: { currentValue: this.value },
  //    }).catch(() => undefined);
  //    console.log("modal return value",returnedValue);
  //}
  async _openModal() {
    const e = await E(this, x, {
      data: {
        currentValue: this.value
      }
    }).catch(() => {
    });
    console.log("modal return value", e), e?.selection && (this.value = e.selection, O(this, c, d).call(this));
  }
  render() {
    return l`
            
        ${this.value ? l`
              <div class="preview">
                <i class="${this.value}" style="font-size:40px;"></i>
                <div class="label">${this.value}</div>
              </div>
              <uui-button @click=${this._openModal} look="secondary" compact>
                Change Icon
              </uui-button>
            ` : l`
              <uui-button @click=${this._openModal} look="primary">
                Choose Flaticon Icon
              </uui-button>
            `}
        `;
  }
};
c = /* @__PURE__ */ new WeakSet();
d = function() {
  this.dispatchEvent(new g());
};
i.styles = [
  v(h),
  m`
    .preview {
      display: flex;
      align-items: center;
      gap: 16px;
      padding: 16px;
      background: var(--uui-color-surface-alt);
      border-radius: 8px;
      margin-bottom: 8px;
    }
    .label {
      font-family: monospace;
      font-size: 14px;
      color: var(--uui-color-text);
    }
    :host { display: block; }
  `
];
p([
  f({ type: String })
], i.prototype, "value", 2);
i = p([
  _("uthemes-flaticon-picker")
], i);
const S = i;
export {
  i as FlaticonPickerElement,
  S as default
};
//# sourceMappingURL=flaticon-picker.element-Ciz_OXqI.js.map

import { n as g, x as h, r as v, f as w, i as y, t as _ } from "./flaticon-DoABHAFr.js";
import { UmbModalBaseElement as b } from "@umbraco-cms/backoffice/modal";
function d(e) {
  return g({ ...e, state: !0, attribute: !1 });
}
const x = [
  {
    name: "flaticon-home",
    search: "home"
  },
  {
    name: "flaticon-headphone",
    search: "headphone"
  },
  {
    name: "flaticon-rise",
    search: "rise"
  },
  {
    name: "flaticon-conversation",
    search: "conversation"
  },
  {
    name: "flaticon-right-arrow",
    search: "right arrow"
  },
  {
    name: "flaticon-up-chevron",
    search: "up chevron"
  },
  {
    name: "flaticon-down-arrow",
    search: "down arrow"
  },
  {
    name: "flaticon-searching",
    search: "searching"
  },
  {
    name: "flaticon-right-chevron",
    search: "right chevron"
  },
  {
    name: "flaticon-play-button",
    search: "play button"
  },
  {
    name: "flaticon-analytics",
    search: "analytics"
  },
  {
    name: "flaticon-office-building",
    search: "office building"
  },
  {
    name: "flaticon-retirement",
    search: "retirement"
  },
  {
    name: "flaticon-development",
    search: "development"
  },
  {
    name: "flaticon-strategy",
    search: "strategy"
  },
  {
    name: "flaticon-knowledge",
    search: "knowledge"
  },
  {
    name: "flaticon-risk-management",
    search: "risk management"
  },
  {
    name: "flaticon-united",
    search: "united"
  },
  {
    name: "flaticon-monitor",
    search: "monitor"
  },
  {
    name: "flaticon-clock",
    search: "clock"
  },
  {
    name: "flaticon-advice",
    search: "advice"
  },
  {
    name: "flaticon-right-arrow-1",
    search: "right arrow 1"
  },
  {
    name: "flaticon-diagonal-arrow",
    search: "diagonal arrow"
  },
  {
    name: "flaticon-meeting",
    search: "meeting"
  },
  {
    name: "flaticon-paper",
    search: "paper"
  },
  {
    name: "flaticon-analysis",
    search: "analysis"
  },
  {
    name: "flaticon-zoom-in",
    search: "zoom in"
  },
  {
    name: "flaticon-cartoon",
    search: "cartoon"
  },
  {
    name: "flaticon-quote",
    search: "quote"
  },
  {
    name: "flaticon-customer-service",
    search: "customer service"
  },
  {
    name: "flaticon-clock-1",
    search: "clock 1"
  },
  {
    name: "flaticon-global",
    search: "global"
  },
  {
    name: "flaticon-downloads",
    search: "downloads"
  },
  {
    name: "flaticon-submit",
    search: "submit"
  },
  {
    name: "flaticon-idea",
    search: "idea"
  },
  {
    name: "flaticon-star",
    search: "star"
  },
  {
    name: "flaticon-diamond",
    search: "diamond"
  },
  {
    name: "flaticon-feedback",
    search: "feedback"
  },
  {
    name: "flaticon-send",
    search: "send"
  },
  {
    name: "flaticon-up-arrow",
    search: "up arrow"
  },
  {
    name: "flaticon-location",
    search: "location"
  },
  {
    name: "flaticon-share",
    search: "share"
  },
  {
    name: "flaticon-zigzag",
    search: "zigzag"
  },
  {
    name: "flaticon-whatsapp",
    search: "whatsapp"
  },
  {
    name: "flaticon-newsletter",
    search: "newsletter"
  },
  {
    name: "flaticon-star-1",
    search: "star 1"
  },
  {
    name: "flaticon-half-star",
    search: "half star"
  },
  {
    name: "flaticon-chat",
    search: "chat"
  },
  {
    name: "flaticon-expand-arrows",
    search: "expand arrows"
  },
  {
    name: "flaticon-money-growth",
    search: "money growth"
  },
  {
    name: "flaticon-analysis-1",
    search: "analysis 1"
  },
  {
    name: "flaticon-trophy",
    search: "trophy"
  },
  {
    name: "flaticon-speech-balloon",
    search: "speech balloon"
  },
  {
    name: "flaticon-scroll",
    search: "scroll"
  },
  {
    name: "flaticon-time-management",
    search: "time management"
  },
  {
    name: "flaticon-download-pdf",
    search: "download pdf"
  },
  {
    name: "flaticon-download",
    search: "download"
  },
  {
    name: "flaticon-difficulties",
    search: "difficulties"
  },
  {
    name: "flaticon-achievement",
    search: "achievement"
  },
  {
    name: "flaticon-chat-1",
    search: "chat 1"
  },
  {
    name: "flaticon-customer-service-1",
    search: "customer service 1"
  },
  {
    name: "flaticon-chat-2",
    search: "chat 2"
  },
  {
    name: "flaticon-mail",
    search: "mail"
  },
  {
    name: "flaticon-cityscape",
    search: "cityscape"
  },
  {
    name: "flaticon-location-1",
    search: "location 1"
  },
  {
    name: "flaticon-down-arrow-1",
    search: "down arrow 1"
  }
];
var k = Object.defineProperty, $ = Object.getOwnPropertyDescriptor, f = (e) => {
  throw TypeError(e);
}, l = (e, a, t, c) => {
  for (var n = c > 1 ? void 0 : c ? $(a, t) : a, r = e.length - 1, s; r >= 0; r--)
    (s = e[r]) && (n = (c ? s(a, t, n) : s(n)) || n);
  return c && n && k(a, t, n), n;
}, C = (e, a, t) => a.has(e) || f("Cannot " + t), z = (e, a, t) => a.has(e) ? f("Cannot add the same private member more than once") : a instanceof WeakSet ? a.add(e) : a.set(e, t), m = (e, a, t) => (C(e, a, "access private method"), t), o, p, u;
let i = class extends b {
  constructor() {
    super(...arguments), z(this, o), this._search = "", this._selected = this.data?.currentValue || "", this._icons = x;
  }
  _filtered() {
    if (!this._search) return this._icons;
    const e = this._search.toLowerCase();
    return this._icons.filter(
      (a) => a.name.includes(e) || a.search.toLowerCase().includes(e)
    );
  }
  _select(e) {
    this._selected = e, this.modalContext?.setValue({ selection: this._selected });
  }
  render() {
    return h`
      
        <umb-body-layout
        headline="Flaticon Icons"
        alias="FlaticonPicker">

        <!-- Search in header -->
        <uui-input
          slot="header"
          placeholder="Search 3,500+ icons..."
          .value=${this._search}
          @input=${(e) => this._search = e.target.value}
          style="width:100%; margin: 0 16px;">
          <uui-icon name="search" slot="prepend"></uui-icon>
        </uui-input>

       <!-- Radio Button Grid -->
        <div class="icon-grid">
          ${this._filtered().map((e) => h`
            <label class="icon-item">
              <input
                type="radio"
                name="flaticon-icon"
                value=${e.name}
                ?checked=${this._selected === e.name}
                @change=${() => this._select(e.name)} />
              <div class="icon-preview">
                <i class="${e.name}"></i>
                <small>${e.name.replace("flaticon-", "")}</small>
              </div>
            </label>
          `)}
        </div>

             <div slot="actions">
          <uui-button @click=${m(this, o, p)} look="secondary">
            Cancel
          </uui-button>
          <uui-button
          
            @click=${m(this, o, u)}
            look="primary"
            color="positive"
            ?disabled=${!this._selected}>
            Submit
          </div>
      </umb-body-layout>
    `;
  }
};
o = /* @__PURE__ */ new WeakSet();
p = function() {
  this.modalContext?.reject();
};
u = function() {
  this._selected && this.modalContext?.submit();
};
i.styles = [
  v(w),
  y`
    .icon-grid {
        display: grid;
        grid-template-columns: repeat(auto-fill, minmax(110px, 1fr));
        gap: 16px;
        padding: 20px;
        overflow-y: auto;
        height: calc(100vh - 180px);
      }

      .icon-item {
        cursor: pointer;
        display: flex;
        flex-direction: column;
        align-items: center;
        padding: 12px;
        border: 2px solid transparent;
        border-radius: 8px;
        transition: all 0.2s;
      }

      .icon-item:hover {
        background: var(--uui-color-surface-emphasis);
      }

      .icon-item input[type="radio"] {
        position: absolute;
        opacity: 0;
        width: 0;
        height: 0;
      }

      .icon-item input[type="radio"]:checked + .icon-preview {
        border: 2px solid var(--uui-color-selected);
        background: var(--uui-color-selected-alt);
        border-radius: 8px;
        padding: 8px;
      }

      .icon-preview {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 6px;
        width: 100%;
      }

      .icon-preview i {
        font-size: 36px;
      }

      small {
        font-size: 10px;
        color: var(--uui-color-text-alt);
        word-break: break-all;
        text-align: center;
      }

      .sticky-footer {
        position: sticky;
        bottom: 0;
        left: 0;
        right: 0;
        padding: 16px;
        background: var(--uui-color-surface);
        border-top: 1px solid var(--uui-color-border);
        display: flex;
        justify-content: flex-end;
        gap: 12px;
        z-index: 10;
      }
      `
];
l([
  d()
], i.prototype, "_search", 2);
l([
  d()
], i.prototype, "_selected", 2);
i = l([
  _("uthemes-flaticon-picker-modal")
], i);
const F = i;
export {
  i as FlaticonPickerModalElement,
  F as default
};
//# sourceMappingURL=flaticon-picker-modal.element-BS6fFPfV.js.map

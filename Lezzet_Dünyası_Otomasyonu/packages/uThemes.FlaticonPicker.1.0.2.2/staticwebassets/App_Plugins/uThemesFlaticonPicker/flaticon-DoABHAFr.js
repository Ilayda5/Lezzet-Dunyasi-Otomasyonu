const U = globalThis, R = U.ShadowRoot && (U.ShadyCSS === void 0 || U.ShadyCSS.nativeShadow) && "adoptedStyleSheets" in Document.prototype && "replace" in CSSStyleSheet.prototype, z = Symbol(), B = /* @__PURE__ */ new WeakMap();
let X = class {
  constructor(t, e, n) {
    if (this._$cssResult$ = !0, n !== z) throw Error("CSSResult is not constructable. Use `unsafeCSS` or `css` instead.");
    this.cssText = t, this.t = e;
  }
  get styleSheet() {
    let t = this.o;
    const e = this.t;
    if (R && t === void 0) {
      const n = e !== void 0 && e.length === 1;
      n && (t = B.get(e)), t === void 0 && ((this.o = t = new CSSStyleSheet()).replaceSync(this.cssText), n && B.set(e, t));
    }
    return t;
  }
  toString() {
    return this.cssText;
  }
};
const ot = (s) => new X(typeof s == "string" ? s : s + "", void 0, z), xt = (s, ...t) => {
  const e = s.length === 1 ? s[0] : t.reduce(((n, o, i) => n + ((r) => {
    if (r._$cssResult$ === !0) return r.cssText;
    if (typeof r == "number") return r;
    throw Error("Value passed to 'css' function must be a 'css' function result: " + r + ". Use 'unsafeCSS' to pass non-literal values, but take care to ensure page security.");
  })(o) + s[i + 1]), s[0]);
  return new X(e, s, z);
}, st = (s, t) => {
  if (R) s.adoptedStyleSheets = t.map(((e) => e instanceof CSSStyleSheet ? e : e.styleSheet));
  else for (const e of t) {
    const n = document.createElement("style"), o = U.litNonce;
    o !== void 0 && n.setAttribute("nonce", o), n.textContent = e.cssText, s.appendChild(n);
  }
}, q = R ? (s) => s : (s) => s instanceof CSSStyleSheet ? ((t) => {
  let e = "";
  for (const n of t.cssRules) e += n.cssText;
  return ot(e);
})(s) : s;
const { is: it, defineProperty: rt, getOwnPropertyDescriptor: at, getOwnPropertyNames: ct, getOwnPropertySymbols: lt, getPrototypeOf: ht } = Object, H = globalThis, V = H.trustedTypes, ft = V ? V.emptyScript : "", dt = H.reactiveElementPolyfillSupport, w = (s, t) => s, M = { toAttribute(s, t) {
  switch (t) {
    case Boolean:
      s = s ? ft : null;
      break;
    case Object:
    case Array:
      s = s == null ? s : JSON.stringify(s);
  }
  return s;
}, fromAttribute(s, t) {
  let e = s;
  switch (t) {
    case Boolean:
      e = s !== null;
      break;
    case Number:
      e = s === null ? null : Number(s);
      break;
    case Object:
    case Array:
      try {
        e = JSON.parse(s);
      } catch {
        e = null;
      }
  }
  return e;
} }, j = (s, t) => !it(s, t), W = { attribute: !0, type: String, converter: M, reflect: !1, useDefault: !1, hasChanged: j };
Symbol.metadata ??= Symbol("metadata"), H.litPropertyMetadata ??= /* @__PURE__ */ new WeakMap();
let g = class extends HTMLElement {
  static addInitializer(t) {
    this._$Ei(), (this.l ??= []).push(t);
  }
  static get observedAttributes() {
    return this.finalize(), this._$Eh && [...this._$Eh.keys()];
  }
  static createProperty(t, e = W) {
    if (e.state && (e.attribute = !1), this._$Ei(), this.prototype.hasOwnProperty(t) && ((e = Object.create(e)).wrapped = !0), this.elementProperties.set(t, e), !e.noAccessor) {
      const n = Symbol(), o = this.getPropertyDescriptor(t, n, e);
      o !== void 0 && rt(this.prototype, t, o);
    }
  }
  static getPropertyDescriptor(t, e, n) {
    const { get: o, set: i } = at(this.prototype, t) ?? { get() {
      return this[e];
    }, set(r) {
      this[e] = r;
    } };
    return { get: o, set(r) {
      const c = o?.call(this);
      i?.call(this, r), this.requestUpdate(t, c, n);
    }, configurable: !0, enumerable: !0 };
  }
  static getPropertyOptions(t) {
    return this.elementProperties.get(t) ?? W;
  }
  static _$Ei() {
    if (this.hasOwnProperty(w("elementProperties"))) return;
    const t = ht(this);
    t.finalize(), t.l !== void 0 && (this.l = [...t.l]), this.elementProperties = new Map(t.elementProperties);
  }
  static finalize() {
    if (this.hasOwnProperty(w("finalized"))) return;
    if (this.finalized = !0, this._$Ei(), this.hasOwnProperty(w("properties"))) {
      const e = this.properties, n = [...ct(e), ...lt(e)];
      for (const o of n) this.createProperty(o, e[o]);
    }
    const t = this[Symbol.metadata];
    if (t !== null) {
      const e = litPropertyMetadata.get(t);
      if (e !== void 0) for (const [n, o] of e) this.elementProperties.set(n, o);
    }
    this._$Eh = /* @__PURE__ */ new Map();
    for (const [e, n] of this.elementProperties) {
      const o = this._$Eu(e, n);
      o !== void 0 && this._$Eh.set(o, e);
    }
    this.elementStyles = this.finalizeStyles(this.styles);
  }
  static finalizeStyles(t) {
    const e = [];
    if (Array.isArray(t)) {
      const n = new Set(t.flat(1 / 0).reverse());
      for (const o of n) e.unshift(q(o));
    } else t !== void 0 && e.push(q(t));
    return e;
  }
  static _$Eu(t, e) {
    const n = e.attribute;
    return n === !1 ? void 0 : typeof n == "string" ? n : typeof t == "string" ? t.toLowerCase() : void 0;
  }
  constructor() {
    super(), this._$Ep = void 0, this.isUpdatePending = !1, this.hasUpdated = !1, this._$Em = null, this._$Ev();
  }
  _$Ev() {
    this._$ES = new Promise(((t) => this.enableUpdating = t)), this._$AL = /* @__PURE__ */ new Map(), this._$E_(), this.requestUpdate(), this.constructor.l?.forEach(((t) => t(this)));
  }
  addController(t) {
    (this._$EO ??= /* @__PURE__ */ new Set()).add(t), this.renderRoot !== void 0 && this.isConnected && t.hostConnected?.();
  }
  removeController(t) {
    this._$EO?.delete(t);
  }
  _$E_() {
    const t = /* @__PURE__ */ new Map(), e = this.constructor.elementProperties;
    for (const n of e.keys()) this.hasOwnProperty(n) && (t.set(n, this[n]), delete this[n]);
    t.size > 0 && (this._$Ep = t);
  }
  createRenderRoot() {
    const t = this.shadowRoot ?? this.attachShadow(this.constructor.shadowRootOptions);
    return st(t, this.constructor.elementStyles), t;
  }
  connectedCallback() {
    this.renderRoot ??= this.createRenderRoot(), this.enableUpdating(!0), this._$EO?.forEach(((t) => t.hostConnected?.()));
  }
  enableUpdating(t) {
  }
  disconnectedCallback() {
    this._$EO?.forEach(((t) => t.hostDisconnected?.()));
  }
  attributeChangedCallback(t, e, n) {
    this._$AK(t, n);
  }
  _$ET(t, e) {
    const n = this.constructor.elementProperties.get(t), o = this.constructor._$Eu(t, n);
    if (o !== void 0 && n.reflect === !0) {
      const i = (n.converter?.toAttribute !== void 0 ? n.converter : M).toAttribute(e, n.type);
      this._$Em = t, i == null ? this.removeAttribute(o) : this.setAttribute(o, i), this._$Em = null;
    }
  }
  _$AK(t, e) {
    const n = this.constructor, o = n._$Eh.get(t);
    if (o !== void 0 && this._$Em !== o) {
      const i = n.getPropertyOptions(o), r = typeof i.converter == "function" ? { fromAttribute: i.converter } : i.converter?.fromAttribute !== void 0 ? i.converter : M;
      this._$Em = o;
      const c = r.fromAttribute(e, i.type);
      this[o] = c ?? this._$Ej?.get(o) ?? c, this._$Em = null;
    }
  }
  requestUpdate(t, e, n) {
    if (t !== void 0) {
      const o = this.constructor, i = this[t];
      if (n ??= o.getPropertyOptions(t), !((n.hasChanged ?? j)(i, e) || n.useDefault && n.reflect && i === this._$Ej?.get(t) && !this.hasAttribute(o._$Eu(t, n)))) return;
      this.C(t, e, n);
    }
    this.isUpdatePending === !1 && (this._$ES = this._$EP());
  }
  C(t, e, { useDefault: n, reflect: o, wrapped: i }, r) {
    n && !(this._$Ej ??= /* @__PURE__ */ new Map()).has(t) && (this._$Ej.set(t, r ?? e ?? this[t]), i !== !0 || r !== void 0) || (this._$AL.has(t) || (this.hasUpdated || n || (e = void 0), this._$AL.set(t, e)), o === !0 && this._$Em !== t && (this._$Eq ??= /* @__PURE__ */ new Set()).add(t));
  }
  async _$EP() {
    this.isUpdatePending = !0;
    try {
      await this._$ES;
    } catch (e) {
      Promise.reject(e);
    }
    const t = this.scheduleUpdate();
    return t != null && await t, !this.isUpdatePending;
  }
  scheduleUpdate() {
    return this.performUpdate();
  }
  performUpdate() {
    if (!this.isUpdatePending) return;
    if (!this.hasUpdated) {
      if (this.renderRoot ??= this.createRenderRoot(), this._$Ep) {
        for (const [o, i] of this._$Ep) this[o] = i;
        this._$Ep = void 0;
      }
      const n = this.constructor.elementProperties;
      if (n.size > 0) for (const [o, i] of n) {
        const { wrapped: r } = i, c = this[o];
        r !== !0 || this._$AL.has(o) || c === void 0 || this.C(o, void 0, i, c);
      }
    }
    let t = !1;
    const e = this._$AL;
    try {
      t = this.shouldUpdate(e), t ? (this.willUpdate(e), this._$EO?.forEach(((n) => n.hostUpdate?.())), this.update(e)) : this._$EM();
    } catch (n) {
      throw t = !1, this._$EM(), n;
    }
    t && this._$AE(e);
  }
  willUpdate(t) {
  }
  _$AE(t) {
    this._$EO?.forEach(((e) => e.hostUpdated?.())), this.hasUpdated || (this.hasUpdated = !0, this.firstUpdated(t)), this.updated(t);
  }
  _$EM() {
    this._$AL = /* @__PURE__ */ new Map(), this.isUpdatePending = !1;
  }
  get updateComplete() {
    return this.getUpdateComplete();
  }
  getUpdateComplete() {
    return this._$ES;
  }
  shouldUpdate(t) {
    return !0;
  }
  update(t) {
    this._$Eq &&= this._$Eq.forEach(((e) => this._$ET(e, this[e]))), this._$EM();
  }
  updated(t) {
  }
  firstUpdated(t) {
  }
};
g.elementStyles = [], g.shadowRootOptions = { mode: "open" }, g[w("elementProperties")] = /* @__PURE__ */ new Map(), g[w("finalized")] = /* @__PURE__ */ new Map(), dt?.({ ReactiveElement: g }), (H.reactiveElementVersions ??= []).push("2.1.1");
const D = globalThis, T = D.trustedTypes, F = T ? T.createPolicy("lit-html", { createHTML: (s) => s }) : void 0, Y = "$lit$", $ = `lit$${Math.random().toFixed(9).slice(2)}$`, tt = "?" + $, pt = `<${tt}>`, b = document, E = () => b.createComment(""), S = (s) => s === null || typeof s != "object" && typeof s != "function", L = Array.isArray, ut = (s) => L(s) || typeof s?.[Symbol.iterator] == "function", k = `[ 	
\f\r]`, v = /<(?:(!--|\/[^a-zA-Z])|(\/?[a-zA-Z][^>\s]*)|(\/?$))/g, J = /-->/g, K = />/g, _ = RegExp(`>|${k}(?:([^\\s"'>=/]+)(${k}*=${k}*(?:[^ 	
\f\r"'\`<>=]|("|')|))|$)`, "g"), Z = /'/g, G = /"/g, et = /^(?:script|style|textarea|title)$/i, $t = (s) => (t, ...e) => ({ _$litType$: s, strings: t, values: e }), Ot = $t(1), y = Symbol.for("lit-noChange"), f = Symbol.for("lit-nothing"), Q = /* @__PURE__ */ new WeakMap(), m = b.createTreeWalker(b, 129);
function nt(s, t) {
  if (!L(s) || !s.hasOwnProperty("raw")) throw Error("invalid template strings array");
  return F !== void 0 ? F.createHTML(t) : t;
}
const _t = (s, t) => {
  const e = s.length - 1, n = [];
  let o, i = t === 2 ? "<svg>" : t === 3 ? "<math>" : "", r = v;
  for (let c = 0; c < e; c++) {
    const a = s[c];
    let h, d, l = -1, p = 0;
    for (; p < a.length && (r.lastIndex = p, d = r.exec(a), d !== null); ) p = r.lastIndex, r === v ? d[1] === "!--" ? r = J : d[1] !== void 0 ? r = K : d[2] !== void 0 ? (et.test(d[2]) && (o = RegExp("</" + d[2], "g")), r = _) : d[3] !== void 0 && (r = _) : r === _ ? d[0] === ">" ? (r = o ?? v, l = -1) : d[1] === void 0 ? l = -2 : (l = r.lastIndex - d[2].length, h = d[1], r = d[3] === void 0 ? _ : d[3] === '"' ? G : Z) : r === G || r === Z ? r = _ : r === J || r === K ? r = v : (r = _, o = void 0);
    const u = r === _ && s[c + 1].startsWith("/>") ? " " : "";
    i += r === v ? a + pt : l >= 0 ? (n.push(h), a.slice(0, l) + Y + a.slice(l) + $ + u) : a + $ + (l === -2 ? c : u);
  }
  return [nt(s, i + (s[e] || "<?>") + (t === 2 ? "</svg>" : t === 3 ? "</math>" : "")), n];
};
class C {
  constructor({ strings: t, _$litType$: e }, n) {
    let o;
    this.parts = [];
    let i = 0, r = 0;
    const c = t.length - 1, a = this.parts, [h, d] = _t(t, e);
    if (this.el = C.createElement(h, n), m.currentNode = this.el.content, e === 2 || e === 3) {
      const l = this.el.content.firstChild;
      l.replaceWith(...l.childNodes);
    }
    for (; (o = m.nextNode()) !== null && a.length < c; ) {
      if (o.nodeType === 1) {
        if (o.hasAttributes()) for (const l of o.getAttributeNames()) if (l.endsWith(Y)) {
          const p = d[r++], u = o.getAttribute(l).split($), x = /([.?@])?(.*)/.exec(p);
          a.push({ type: 1, index: i, name: x[2], strings: u, ctor: x[1] === "." ? bt : x[1] === "?" ? gt : x[1] === "@" ? yt : N }), o.removeAttribute(l);
        } else l.startsWith($) && (a.push({ type: 6, index: i }), o.removeAttribute(l));
        if (et.test(o.tagName)) {
          const l = o.textContent.split($), p = l.length - 1;
          if (p > 0) {
            o.textContent = T ? T.emptyScript : "";
            for (let u = 0; u < p; u++) o.append(l[u], E()), m.nextNode(), a.push({ type: 2, index: ++i });
            o.append(l[p], E());
          }
        }
      } else if (o.nodeType === 8) if (o.data === tt) a.push({ type: 2, index: i });
      else {
        let l = -1;
        for (; (l = o.data.indexOf($, l + 1)) !== -1; ) a.push({ type: 7, index: i }), l += $.length - 1;
      }
      i++;
    }
  }
  static createElement(t, e) {
    const n = b.createElement("template");
    return n.innerHTML = t, n;
  }
}
function A(s, t, e = s, n) {
  if (t === y) return t;
  let o = n !== void 0 ? e._$Co?.[n] : e._$Cl;
  const i = S(t) ? void 0 : t._$litDirective$;
  return o?.constructor !== i && (o?._$AO?.(!1), i === void 0 ? o = void 0 : (o = new i(s), o._$AT(s, e, n)), n !== void 0 ? (e._$Co ??= [])[n] = o : e._$Cl = o), o !== void 0 && (t = A(s, o._$AS(s, t.values), o, n)), t;
}
class mt {
  constructor(t, e) {
    this._$AV = [], this._$AN = void 0, this._$AD = t, this._$AM = e;
  }
  get parentNode() {
    return this._$AM.parentNode;
  }
  get _$AU() {
    return this._$AM._$AU;
  }
  u(t) {
    const { el: { content: e }, parts: n } = this._$AD, o = (t?.creationScope ?? b).importNode(e, !0);
    m.currentNode = o;
    let i = m.nextNode(), r = 0, c = 0, a = n[0];
    for (; a !== void 0; ) {
      if (r === a.index) {
        let h;
        a.type === 2 ? h = new P(i, i.nextSibling, this, t) : a.type === 1 ? h = new a.ctor(i, a.name, a.strings, this, t) : a.type === 6 && (h = new At(i, this, t)), this._$AV.push(h), a = n[++c];
      }
      r !== a?.index && (i = m.nextNode(), r++);
    }
    return m.currentNode = b, o;
  }
  p(t) {
    let e = 0;
    for (const n of this._$AV) n !== void 0 && (n.strings !== void 0 ? (n._$AI(t, n, e), e += n.strings.length - 2) : n._$AI(t[e])), e++;
  }
}
class P {
  get _$AU() {
    return this._$AM?._$AU ?? this._$Cv;
  }
  constructor(t, e, n, o) {
    this.type = 2, this._$AH = f, this._$AN = void 0, this._$AA = t, this._$AB = e, this._$AM = n, this.options = o, this._$Cv = o?.isConnected ?? !0;
  }
  get parentNode() {
    let t = this._$AA.parentNode;
    const e = this._$AM;
    return e !== void 0 && t?.nodeType === 11 && (t = e.parentNode), t;
  }
  get startNode() {
    return this._$AA;
  }
  get endNode() {
    return this._$AB;
  }
  _$AI(t, e = this) {
    t = A(this, t, e), S(t) ? t === f || t == null || t === "" ? (this._$AH !== f && this._$AR(), this._$AH = f) : t !== this._$AH && t !== y && this._(t) : t._$litType$ !== void 0 ? this.$(t) : t.nodeType !== void 0 ? this.T(t) : ut(t) ? this.k(t) : this._(t);
  }
  O(t) {
    return this._$AA.parentNode.insertBefore(t, this._$AB);
  }
  T(t) {
    this._$AH !== t && (this._$AR(), this._$AH = this.O(t));
  }
  _(t) {
    this._$AH !== f && S(this._$AH) ? this._$AA.nextSibling.data = t : this.T(b.createTextNode(t)), this._$AH = t;
  }
  $(t) {
    const { values: e, _$litType$: n } = t, o = typeof n == "number" ? this._$AC(t) : (n.el === void 0 && (n.el = C.createElement(nt(n.h, n.h[0]), this.options)), n);
    if (this._$AH?._$AD === o) this._$AH.p(e);
    else {
      const i = new mt(o, this), r = i.u(this.options);
      i.p(e), this.T(r), this._$AH = i;
    }
  }
  _$AC(t) {
    let e = Q.get(t.strings);
    return e === void 0 && Q.set(t.strings, e = new C(t)), e;
  }
  k(t) {
    L(this._$AH) || (this._$AH = [], this._$AR());
    const e = this._$AH;
    let n, o = 0;
    for (const i of t) o === e.length ? e.push(n = new P(this.O(E()), this.O(E()), this, this.options)) : n = e[o], n._$AI(i), o++;
    o < e.length && (this._$AR(n && n._$AB.nextSibling, o), e.length = o);
  }
  _$AR(t = this._$AA.nextSibling, e) {
    for (this._$AP?.(!1, !0, e); t !== this._$AB; ) {
      const n = t.nextSibling;
      t.remove(), t = n;
    }
  }
  setConnected(t) {
    this._$AM === void 0 && (this._$Cv = t, this._$AP?.(t));
  }
}
class N {
  get tagName() {
    return this.element.tagName;
  }
  get _$AU() {
    return this._$AM._$AU;
  }
  constructor(t, e, n, o, i) {
    this.type = 1, this._$AH = f, this._$AN = void 0, this.element = t, this.name = e, this._$AM = o, this.options = i, n.length > 2 || n[0] !== "" || n[1] !== "" ? (this._$AH = Array(n.length - 1).fill(new String()), this.strings = n) : this._$AH = f;
  }
  _$AI(t, e = this, n, o) {
    const i = this.strings;
    let r = !1;
    if (i === void 0) t = A(this, t, e, 0), r = !S(t) || t !== this._$AH && t !== y, r && (this._$AH = t);
    else {
      const c = t;
      let a, h;
      for (t = i[0], a = 0; a < i.length - 1; a++) h = A(this, c[n + a], e, a), h === y && (h = this._$AH[a]), r ||= !S(h) || h !== this._$AH[a], h === f ? t = f : t !== f && (t += (h ?? "") + i[a + 1]), this._$AH[a] = h;
    }
    r && !o && this.j(t);
  }
  j(t) {
    t === f ? this.element.removeAttribute(this.name) : this.element.setAttribute(this.name, t ?? "");
  }
}
class bt extends N {
  constructor() {
    super(...arguments), this.type = 3;
  }
  j(t) {
    this.element[this.name] = t === f ? void 0 : t;
  }
}
class gt extends N {
  constructor() {
    super(...arguments), this.type = 4;
  }
  j(t) {
    this.element.toggleAttribute(this.name, !!t && t !== f);
  }
}
class yt extends N {
  constructor(t, e, n, o, i) {
    super(t, e, n, o, i), this.type = 5;
  }
  _$AI(t, e = this) {
    if ((t = A(this, t, e, 0) ?? f) === y) return;
    const n = this._$AH, o = t === f && n !== f || t.capture !== n.capture || t.once !== n.once || t.passive !== n.passive, i = t !== f && (n === f || o);
    o && this.element.removeEventListener(this.name, this, n), i && this.element.addEventListener(this.name, this, t), this._$AH = t;
  }
  handleEvent(t) {
    typeof this._$AH == "function" ? this._$AH.call(this.options?.host ?? this.element, t) : this._$AH.handleEvent(t);
  }
}
class At {
  constructor(t, e, n) {
    this.element = t, this.type = 6, this._$AN = void 0, this._$AM = e, this.options = n;
  }
  get _$AU() {
    return this._$AM._$AU;
  }
  _$AI(t) {
    A(this, t);
  }
}
const vt = D.litHtmlPolyfillSupport;
vt?.(C, P), (D.litHtmlVersions ??= []).push("3.3.1");
const wt = (s, t, e) => {
  const n = e?.renderBefore ?? t;
  let o = n._$litPart$;
  if (o === void 0) {
    const i = e?.renderBefore ?? null;
    n._$litPart$ = o = new P(t.insertBefore(E(), i), i, void 0, e ?? {});
  }
  return o._$AI(s), o;
};
const I = globalThis;
class O extends g {
  constructor() {
    super(...arguments), this.renderOptions = { host: this }, this._$Do = void 0;
  }
  createRenderRoot() {
    const t = super.createRenderRoot();
    return this.renderOptions.renderBefore ??= t.firstChild, t;
  }
  update(t) {
    const e = this.render();
    this.hasUpdated || (this.renderOptions.isConnected = this.isConnected), super.update(t), this._$Do = wt(e, this.renderRoot, this.renderOptions);
  }
  connectedCallback() {
    super.connectedCallback(), this._$Do?.setConnected(!0);
  }
  disconnectedCallback() {
    super.disconnectedCallback(), this._$Do?.setConnected(!1);
  }
  render() {
    return y;
  }
}
O._$litElement$ = !0, O.finalized = !0, I.litElementHydrateSupport?.({ LitElement: O });
const Et = I.litElementPolyfillSupport;
Et?.({ LitElement: O });
(I.litElementVersions ??= []).push("4.2.1");
const Mt = (s) => (t, e) => {
  e !== void 0 ? e.addInitializer((() => {
    customElements.define(s, t);
  })) : customElements.define(s, t);
};
const St = { attribute: !0, type: String, converter: M, reflect: !1, hasChanged: j }, Ct = (s = St, t, e) => {
  const { kind: n, metadata: o } = e;
  let i = globalThis.litPropertyMetadata.get(o);
  if (i === void 0 && globalThis.litPropertyMetadata.set(o, i = /* @__PURE__ */ new Map()), n === "setter" && ((s = Object.create(s)).wrapped = !0), i.set(e.name, s), n === "accessor") {
    const { name: r } = e;
    return { set(c) {
      const a = t.get.call(this);
      t.set.call(this, c), this.requestUpdate(r, a, s);
    }, init(c) {
      return c !== void 0 && this.C(r, void 0, s, c), c;
    } };
  }
  if (n === "setter") {
    const { name: r } = e;
    return function(c) {
      const a = this[r];
      t.call(this, c), this.requestUpdate(r, a, s);
    };
  }
  throw Error("Unsupported decorator location: " + n);
};
function Tt(s) {
  return (t, e) => typeof e == "object" ? Ct(s, t, e) : ((n, o, i) => {
    const r = o.hasOwnProperty(i);
    return o.constructor.createProperty(i, n), r ? Object.getOwnPropertyDescriptor(o, i) : void 0;
  })(s, t, e);
}
const Ht = `/*@font-face {
    font-family: "flaticon";
    src: url("/App_Plugins/uThemesFlaticonPickerClient/assets/fonts/flaticon.ttf") format("truetype");
}*/

/*@font-face {
    font-family: "Flaticon";
    src: url("./assets/fonts/flaticon.ttf") format("truetype"),
        url("./assets/fonts/flaticon.woff2") format("woff2"), 
        url("./assets/fonts/flaticon.woff") format("woff");
    font-weight: normal;
    font-style: normal;
}*/
@font-face {
    font-family: "Flaticon";
    src: url("./assets/fonts/flaticon.ttf") format("truetype"),
        url("./assets/fonts/flaticon.woff2") format("woff2"), 
        url("./assets/fonts/flaticon.woff") format("woff");
    font-weight: normal;
    font-style: normal;
    font-display: block;
}


[class^="flaticon-"]::before,
[class*=" flaticon-"]::before {
    font-family: "Flaticon" !important;
    speak: none;
    font-style: normal;
    font-weight: normal;
    font-variant: normal;
    text-transform: none;
    line-height: 1;
    -webkit-font-smoothing: antialiased;
    -moz-osx-font-smoothing: grayscale;
}

.flaticon-home:before {
    content: "\\e900";
}

.flaticon-headphone:before {
    content: "\\f101";
}
.flaticon-rise:before {
    content: "\\f102";
}
.flaticon-conversation:before {
    content: "\\f103";
}
.flaticon-right-arrow:before {
    content: "\\f104";
}
.flaticon-up-chevron:before {
    content: "\\f105";
}
.flaticon-down-arrow:before {
    content: "\\f106";
}
.flaticon-searching:before {
    content: "\\f107";
}
.flaticon-right-chevron:before {
    content: "\\f108";
}
.flaticon-play-button:before {
    content: "\\f109";
}
.flaticon-analytics:before {
    content: "\\f10a";
}
.flaticon-office-building:before {
    content: "\\f10b";
}
.flaticon-retirement:before {
    content: "\\f10c";
}
.flaticon-development:before {
    content: "\\f10d";
}
.flaticon-strategy:before {
    content: "\\f10e";
}
.flaticon-knowledge:before {
    content: "\\f10f";
}
.flaticon-risk-management:before {
    content: "\\f110";
}
.flaticon-united:before {
    content: "\\f111";
}
.flaticon-monitor:before {
    content: "\\f112";
}
.flaticon-clock:before {
    content: "\\f113";
}
.flaticon-advice:before {
    content: "\\f114";
}
.flaticon-right-arrow-1:before {
    content: "\\f115";
}
.flaticon-diagonal-arrow:before {
    content: "\\f116";
}
.flaticon-meeting:before {
    content: "\\f117";
}
.flaticon-paper:before {
    content: "\\f118";
}
.flaticon-analysis:before {
    content: "\\f119";
}
.flaticon-zoom-in:before {
    content: "\\f11a";
}
.flaticon-cartoon:before {
    content: "\\f11b";
}
.flaticon-quote:before {
    content: "\\f11c";
}
.flaticon-customer-service:before {
    content: "\\f11d";
}
.flaticon-clock-1:before {
    content: "\\f11e";
}
.flaticon-global:before {
    content: "\\f11f";
}
.flaticon-downloads:before {
    content: "\\f120";
}
.flaticon-submit:before {
    content: "\\f121";
}
.flaticon-idea:before {
    content: "\\f122";
}
.flaticon-star:before {
    content: "\\f123";
}
.flaticon-diamond:before {
    content: "\\f124";
}
.flaticon-feedback:before {
    content: "\\f125";
}
.flaticon-send:before {
    content: "\\f126";
}
.flaticon-up-arrow:before {
    content: "\\f127";
}
.flaticon-location:before {
    content: "\\f128";
}
.flaticon-share:before {
    content: "\\f129";
}
.flaticon-zigzag:before {
    content: "\\f12a";
}
.flaticon-whatsapp:before {
    content: "\\f12b";
}
.flaticon-newsletter:before {
    content: "\\f12c";
}
.flaticon-star-1:before {
    content: "\\f12d";
}
.flaticon-half-star:before {
    content: "\\f12e";
}
.flaticon-chat:before {
    content: "\\f12f";
}
.flaticon-expand-arrows:before {
    content: "\\f130";
}
.flaticon-money-growth:before {
    content: "\\f131";
}
.flaticon-analysis-1:before {
    content: "\\f132";
}
.flaticon-trophy:before {
    content: "\\f133";
}
.flaticon-speech-balloon:before {
    content: "\\f134";
}
.flaticon-scroll:before {
    content: "\\f135";
}
.flaticon-time-management:before {
    content: "\\f136";
}
.flaticon-download-pdf:before {
    content: "\\f137";
}
.flaticon-download:before {
    content: "\\f138";
}
.flaticon-difficulties:before {
    content: "\\f139";
}
.flaticon-achievement:before {
    content: "\\f13a";
}
.flaticon-chat-1:before {
    content: "\\f13b";
}
.flaticon-customer-service-1:before {
    content: "\\f13c";
}
.flaticon-chat-2:before {
    content: "\\f13d";
}
.flaticon-mail:before {
    content: "\\f13e";
}
.flaticon-cityscape:before {
    content: "\\f13f";
}
.flaticon-location-1:before {
    content: "\\f140";
}
.flaticon-down-arrow-1:before {
    content: "\\f141";
}
`;
export {
  Ht as f,
  xt as i,
  Tt as n,
  ot as r,
  Mt as t,
  Ot as x
};
//# sourceMappingURL=flaticon-DoABHAFr.js.map

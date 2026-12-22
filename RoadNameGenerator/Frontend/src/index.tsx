import { createContext, Component, ComponentType, MouseEvent as ReactMouseEvent, ReactNode, RefObject, useCallback, useContext, useEffect, useLayoutEffect, useMemo, useRef, useState } from "react";
import { createPortal } from "react-dom";
import { ModRegistrar, ModuleRegistryExtend } from "cs2/modding";
import { game, type ActionsSection } from "cs2/bindings";
import { bindValue, trigger, useValue } from "cs2/api";
import { useLocalization } from "cs2/l10n";
import { Panel, Tooltip } from "cs2/ui";
import styles from "./road-names.module.scss";

const group = "roadNameGenerator";
const showButton$ = bindValue<boolean>(group, "showButton", true);
const normalUiSize$ = bindValue<boolean>(group, "normalUiSize", false);
const open$ = bindValue<boolean>(group, "open", false);
const hasInfoSelection$ = bindValue<boolean>(group, "hasInfoSelection", false);
const canScanCity$ = bindValue<boolean>(group, "canScanCity", false);
const hasRoad$ = bindValue<boolean>(group, "hasRoad", false);
const roadName$ = bindValue<string>(group, "roadName", "");
type DistrictRow = { id: string; name: string; style: number; theme: number };
const selectedDistrict$ = bindValue<string>(group, "selectedDistrict", "");
const selectedDistrictName$ = bindValue<string>(group, "selectedDistrictName", "");
const selectedDistrictStyle$ = bindValue<number>(group, "selectedDistrictStyle", -1);
const selectedDistrictTheme$ = bindValue<number>(group, "selectedDistrictTheme", 0);
const districts$ = bindValue<DistrictRow[]>(group, "districts", []);
const token$ = bindValue<string>(group, "token", "");
const message$ = bindValue<string>(group, "message", "");
const customCount$ = bindValue<number>(group, "customCount", 0);
const listError$ = bindValue<boolean>(group, "listError", false);
const exclusionsEnabled$ = bindValue<boolean>(group, "exclusionsEnabled", true);
const excludedCount$ = bindValue<number>(group, "excludedCount", 0);
const exclusionError$ = bindValue<boolean>(group, "exclusionError", false);
const namingStyle$ = bindValue<number>(group, "namingStyle", 0);
const customMode$ = bindValue<number>(group, "customMode", 0);
const numberRamps$ = bindValue<boolean>(group, "numberRamps", true);
const autoNaming$ = bindValue<boolean>(group, "autoNaming", true);
const existingMode$ = bindValue<number>(group, "existingMode", 0);
const overwriteNames$ = bindValue<boolean>(group, "overwriteNames", false);
// Explicit values match the existing saved C# enum; keep Swiss variants together.
const namingStyles = [
    { value: 0, key: "American" }, { value: 1, key: "Australian" },
    { value: 2, key: "British" }, { value: 3, key: "Canadian" },
    { value: 4, key: "Danish" }, { value: 5, key: "Dutch" },
    { value: 6, key: "French" }, { value: 7, key: "German" },
    { value: 21, key: "Greek" },
    { value: 8, key: "Italian" }, { value: 20, key: "Japanese" },
    { value: 9, key: "Mexican" },
    { value: 10, key: "Norwegian" }, { value: 11, key: "Polish" },
    { value: 19, key: "PortugueseBrazil" },
    { value: 18, key: "PortuguesePortugal" },
    { value: 22, key: "Russian" },
    { value: 12, key: "Spanish" }, { value: 13, key: "Swedish" },
    { value: 15, key: "Swiss" }, { value: 14, key: "SwissFrench" },
    { value: 16, key: "SwissItalian" }, { value: 17, key: "SwissRomansh" },
];
const suggestion0$ = bindValue<string>(group, "suggestion0", "");
const suggestion1$ = bindValue<string>(group, "suggestion1", "");
const suggestion2$ = bindValue<string>(group, "suggestion2", "");
const suggestion3$ = bindValue<string>(group, "suggestion3", "");
const suggestion4$ = bindValue<string>(group, "suggestion4", "");

function useText() {
    const { translate } = useLocalization();
    return (key: string) => translate(`RoadNameGenerator.UI.${key}`) ?? key;
}

function useGameMenuOpen() {
    return useValue(game.activeGameScreen$) >= game.GameScreen.pauseMenu;
}

function Launcher({ nativeLauncherClass }: { nativeLauncherClass: string }) {
    const menuOpen = useGameMenuOpen();
    const show = useValue(showButton$);
    const normalSize = useValue(normalUiSize$);
    const t = useText();
    if (!show || menuOpen) return null;
    return <Tooltip tooltip={t("Toggle")}>
        <button className={`${styles.launcher} ${normalSize ? styles.normal : ""} ${nativeLauncherClass}`}
            data-franky-native-launcher={nativeLauncherClass || undefined}
            aria-label={t("Toggle")} onClick={() => trigger(group, "toggle")}>
            <RoadSignIcon className={styles.icon} />
        </button>
    </Tooltip>;
}

type WindowPosition = { left: number; top: number };
type WindowDrag = WindowPosition & { mouseX: number; mouseY: number };
let openBesideInfo: ((footer: HTMLElement) => void) | undefined;
let draggedInfoPosition: WindowPosition | undefined;

function RoadSignIcon({ className }: { className: string }) {
    return <svg viewBox="0 0 32 32" className={className} aria-hidden="true">
        <path d="M15 4h3v25h-3zM3 6h22l5 5-5 5H3z" fill="currentColor" />
        <path d="M8 10h13v2H8z" fill="#0c1e2c" />
        <path d="M7 19h18v6H7l-4-3z" fill="currentColor" />
    </svg>;
}

function getInfoBounds(footer: HTMLElement): DOMRect | undefined {
    const row = footer.getBoundingClientRect();
    const scale = Math.max(1, row.height / 40);
    // Use the outer panel bounds, including any padding around the action bar.
    let bounds: DOMRect | undefined;
    for (let parent = footer.parentElement; parent && parent !== document.body; parent = parent.parentElement) {
        const rect = parent.getBoundingClientRect();
        if (rect.height > row.height + 70 * scale &&
            rect.width >= row.width - 2 && rect.width <= row.width + 66 * scale &&
            Math.abs(rect.bottom - row.bottom) < 40 * scale)
            bounds = rect;
    }
    return bounds;
}

function SelectedInfoActions({ Actions, ...props }: ActionsSection & { Actions: ComponentType<ActionsSection> }) {
    const menuOpen = useGameMenuOpen();
    const show = useValue(showButton$);
    const canOpen = useValue(hasInfoSelection$);
    const t = useText();
    const footer = useRef<HTMLDivElement>(null);
    if (!show || !canOpen || menuOpen)
        return <Actions {...props} />;

    return <div ref={footer} className={styles.infoActions}>
        <div className={styles.nativeActions}><Actions {...props} /></div>
        <div className={styles.infoActionSlot}>
            <Tooltip tooltip={t("Title")}>
                <button type="button" className={styles.infoActionButton} aria-label={t("Title")}
                    onMouseDown={event => event.stopPropagation()}
                    onClick={event => {
                        event.stopPropagation();
                        if (footer.current)
                            openBesideInfo?.(footer.current);
                        trigger(group, "openFromInfo");
                    }}>
                    <RoadSignIcon className={styles.infoActionIcon} />
                </button>
            </Tooltip>
        </div>
    </div>;
}

function clampWindow(position: WindowPosition, bounds: DOMRect): WindowPosition {
    return {
        left: Math.max(8, Math.min(window.innerWidth - bounds.width - 8, position.left)),
        top: Math.max(8, Math.min(window.innerHeight - Math.min(bounds.height, 160) - 8, position.top))
    };
}

function usePanelDrag(ref: RefObject<HTMLDivElement>, moveWindow: (position: WindowPosition) => void) {
    const drag = useRef<WindowDrag | null>(null);
    useEffect(() => {
        const move = (event: MouseEvent) => {
            const start = drag.current;
            if (!start) return;
            const bounds = ref.current?.getBoundingClientRect();
            if (!bounds) return;
            moveWindow(clampWindow({
                left: start.left + event.clientX - start.mouseX,
                top: start.top + event.clientY - start.mouseY
            }, bounds));
        };
        const stop = () => { drag.current = null; };
        window.addEventListener("mousemove", move);
        window.addEventListener("mouseup", stop);
        return () => {
            window.removeEventListener("mousemove", move);
            window.removeEventListener("mouseup", stop);
        };
    }, [ref, moveWindow]);
    return (event: ReactMouseEvent) => {
        if (event.button !== 0) return;
        const bounds = ref.current?.getBoundingClientRect();
        if (!bounds) return;
        drag.current = { mouseX: event.clientX, mouseY: event.clientY, left: bounds.left, top: bounds.top };
        event.preventDefault();
        event.stopPropagation();
    };
}

function NameSourceDropdown({ label, hint, items, selected, onSelect, normalSize, portalHost }: {
    label: string; hint: string; items: { value: number; label: string }[];
    selected: number; onSelect: (value: number) => void; normalSize: boolean;
    portalHost: HTMLDivElement | null;
}) {
    const [open, setOpen] = useState(false);
    const [offset, setOffset] = useState(0);
    const [position, setPosition] = useState({ left: 0, top: 0 });
    const anchor = useRef<HTMLButtonElement>(null);
    const track = useRef<HTMLDivElement>(null);
    const dragging = useRef(false);
    const visible = Math.min(8, items.length);
    const maximum = Math.max(0, items.length - visible);
    const scrollTo = (value: number) => setOffset(Math.max(0, Math.min(maximum, value)));
    useEffect(() => {
        if (!open) return;
        const move = (event: MouseEvent) => {
            if (!dragging.current || !track.current) return;
            const rect = track.current.getBoundingClientRect();
            if (rect.height > 0) scrollTo(Math.round((event.clientY - rect.top) / rect.height * maximum));
        };
        const stop = () => { dragging.current = false; };
        const escape = (event: KeyboardEvent) => {
            if (event.key === "Escape") { setOpen(false); stop(); }
        };
        window.addEventListener("mousemove", move);
        window.addEventListener("mouseup", stop);
        window.addEventListener("keydown", escape);
        return () => {
            window.removeEventListener("mousemove", move);
            window.removeEventListener("mouseup", stop);
            window.removeEventListener("keydown", escape);
            stop();
        };
    }, [open, maximum]);
    const toggle = () => {
        if (!anchor.current) return;
        const rect = anchor.current.getBoundingClientRect();
        const iconHeight = anchor.current.querySelector("svg")?.getBoundingClientRect().height ?? 0;
        const scale = iconHeight / (normalSize ? 16 : 13) || 1;
        const height = (visible * (normalSize ? 32 : 26) + (normalSize ? 10 : 8)) * scale;
        const width = Math.min((normalSize ? 260 : 224) * scale, window.innerWidth - 16);
        const gap = 4 * scale;
        const below = rect.bottom + gap;
        const top = below + height <= window.innerHeight - 8
            ? below : Math.max(8, rect.top - height - gap);
        const left = Math.max(8, Math.min(window.innerWidth - width - 8, rect.right - width));
        setPosition({ left, top });
        scrollTo(Math.max(0, items.findIndex(item => item.value === selected) - 3));
        setOpen(!open);
    };
    return <>
        <Tooltip tooltip={hint}>
            <button ref={anchor} type="button" className={styles.styleToggle}
                aria-expanded={open} onMouseDown={event => event.stopPropagation()}
                onClick={toggle}>
                <span className={styles.styleValue}>{label}</span>
                <svg className={styles.styleIndicator} viewBox="0 0 16 16">
                    <path d={open ? "M3 10l5-5 5 5" : "M3 6l5 5 5-5"}
                        fill="none" stroke="currentColor" strokeWidth="2" />
                </svg>
            </button>
        </Tooltip>
        {open && portalHost && createPortal(<div className={normalSize ? `${styles.styleLayer} ${styles.normal}` : styles.styleLayer}
            onMouseDown={event => { event.stopPropagation(); setOpen(false); dragging.current = false; }}>
            <div className={`${styles.styleMenu} ${maximum === 0 ? styles.shortStyleMenu : ""}`} style={{ left: position.left, top: position.top }}
                onMouseDown={event => event.stopPropagation()}
                onPointerDown={event => event.stopPropagation()}
                onClick={event => event.stopPropagation()}
                onWheel={event => {
                    event.preventDefault(); event.stopPropagation();
                    if (event.deltaY) setOffset(value => Math.max(0, Math.min(maximum,
                        value + (event.deltaY > 0 ? 1 : -1))));
                }}>
                <div className={styles.styleOptions} role="listbox">
                    {items.slice(offset, offset + visible).map(item =>
                        <button key={item.value} type="button" role="option"
                            aria-selected={selected === item.value}
                            className={`${styles.styleItem} ${selected === item.value ? styles.styleSelected : ""}`}
                            onClick={event => { event.stopPropagation(); onSelect(item.value); setOpen(false); }}>
                            {item.label}
                        </button>)}
                </div>
                {maximum > 0 && <div ref={track} className={styles.styleTrack} role="scrollbar" tabIndex={0}
                    aria-orientation="vertical" aria-valuemin={0} aria-valuemax={maximum} aria-valuenow={offset}
                    onMouseDown={event => {
                        if (event.button !== 0) return;
                        event.preventDefault(); event.stopPropagation(); dragging.current = true;
                        const rect = event.currentTarget.getBoundingClientRect();
                        if (rect.height > 0) scrollTo(Math.round((event.clientY - rect.top) / rect.height * maximum));
                    }}
                    onKeyDown={event => {
                        const values: Record<string, number> = { ArrowDown: offset + 1,
                            ArrowUp: offset - 1, PageDown: offset + visible, PageUp: offset - visible,
                            Home: 0, End: maximum };
                        if (event.key in values) {
                            event.preventDefault(); event.stopPropagation(); scrollTo(values[event.key]);
                        }
                    }}>
                    <div className={styles.styleThumb} style={{ height: `${visible / items.length * 100}%`,
                        top: `${offset / items.length * 100}%` }} />
                </div>}
            </div>
        </div>, portalHost)}
    </>;
}

// CS2's draggable Panel works reliably as the main window. The options
// window uses a separate lightweight floating surface instead of mounting
// a second game Panel into the same React component tree.
function SettingsToggle({ label, checked, onChange }: {
    label: string; checked: boolean; onChange: (next: boolean) => void;
}) {
    return <button type="button" role="switch" aria-checked={checked}
        className={styles.toggleRow} onClick={() => onChange(!checked)}>
        <span>{label}</span>
        <span className={`${styles.toggleTrack} ${checked ? styles.toggleActive : ""}`}>
            <span className={styles.toggleKnob} />
        </span>
    </button>;
}

// Isolate rendering failures in the optional settings surface. The main
// road-naming panel must remain available even if the options UI throws.
class SettingsErrorBoundary extends Component<
    { children: ReactNode; onDismiss: () => void },
    { failed: boolean }
> {
    state = { failed: false };

    static getDerivedStateFromError() {
        return { failed: true };
    }

    componentDidCatch(error: Error) {
        console.error("[RoadNameGenerator] Settings UI failed:", error);
    }

    render() {
        if (this.state.failed) {
            return <div className={styles.settingsFallback}>
                <span>Road Name Generator: Settings UI error</span>
                <button type="button" onClick={this.props.onDismiss}>Close</button>
            </div>;
        }
        return this.props.children;
    }
}

const ScanConfirmationContext = createContext<{
    armed: string | null;
    arm: (key: string | null) => void;
}>({ armed: null, arm: () => {} });

function ScanConfirmation({ scope, children }: { scope: object; children: ReactNode }) {
    const [confirmation, setConfirmation] = useState<{ key: string; scope: object } | null>(null);
    const armed = confirmation?.scope === scope ? confirmation.key : null;
    const arm = (key: string | null) => setConfirmation(key ? { key, scope } : null);
    useEffect(() => {
        if (!armed) return;
        const cancel = () => setConfirmation(null);
        const timeout = window.setTimeout(cancel, 5000);
        const escape = (event: KeyboardEvent) => {
            if (event.key === "Escape") cancel();
        };
        window.addEventListener("keydown", escape);
        return () => {
            window.clearTimeout(timeout);
            window.removeEventListener("keydown", escape);
        };
    }, [armed, scope]);
    return <ScanConfirmationContext.Provider value={{ armed, arm }}>{children}</ScanConfirmationContext.Provider>;
}

function ScanButton({ action, label, description = label, hint, run, disabled = false }: {
    action: string; label: string; description?: string; hint: string; run: () => void; disabled?: boolean;
}) {
    const t = useText();
    const confirmation = useContext(ScanConfirmationContext);
    const armed = !disabled && confirmation.armed === action;
    return <Tooltip tooltip={disabled ? description : `${description} · ${hint}`}>
        <button type="button" className={`${styles.scanButton} ${armed ? styles.scanArmed : ""}`}
            disabled={disabled} aria-label={armed ? `${t("ConfirmShort")} · ${description}` : description}
            onPointerDown={event => event.stopPropagation()}
            onMouseDown={event => event.stopPropagation()}
            onClick={event => {
                event.stopPropagation();
                confirmation.arm(armed ? null : action);
                if (armed) run();
            }}>
            {armed ? t("ConfirmShort") : label}
        </button>
    </Tooltip>;
}

function RoadNamesPanel() {
    const menuOpen = useGameMenuOpen();
    const [portalHost, setPortalHost] = useState<HTMLDivElement | null>(null);
    const show = useValue(showButton$);
    const open = useValue(open$);
    const normalSize = useValue(normalUiSize$);
    const sizeClass = normalSize ? styles.normal : "";
    const hasRoad = useValue(hasRoad$);
    const canScanCity = useValue(canScanCity$);
    const roadName = useValue(roadName$);
    const selectedDistrict = useValue(selectedDistrict$);
    const selectedDistrictName = useValue(selectedDistrictName$);
    const selectedDistrictStyle = useValue(selectedDistrictStyle$);
    const selectedDistrictTheme = useValue(selectedDistrictTheme$);
    const districts = useValue(districts$);
    const token = useValue(token$);
    const message = useValue(message$);
    const count = useValue(customCount$);
    const listError = useValue(listError$);
    const namingStyle = useValue(namingStyle$);
    const excludedCount = useValue(excludedCount$);
    const exclusionsEnabled = useValue(exclusionsEnabled$);
    const exclusionError = useValue(exclusionError$);
    const customMode = useValue(customMode$);
    const numberRamps = useValue(numberRamps$);
    const autoNaming = useValue(autoNaming$);
    const existingMode = useValue(existingMode$);
    const overwriteNames = useValue(overwriteNames$);
    const [optionsWindow, setOptionsWindow] = useState<"settings" | "districts" | null>(null);
    const [contextAnchor, setContextAnchor] = useState<{ footer: HTMLElement; initial?: DOMRect } | null>(null);
    const [contextPosition, setContextPosition] = useState<WindowPosition | null>(null);
    const contextRef = useRef<HTMLDivElement>(null);
    const moveContext = useCallback((position: WindowPosition) => {
        draggedInfoPosition = position;
        setContextPosition(position);
    }, []);
    const startContextDrag = usePanelDrag(contextRef, moveContext);
    const [settingsPosition, setSettingsPosition] = useState({ left: 8, top: 8 });
    const mainContentRef = useRef<HTMLDivElement>(null);
    const settingsRef = useRef<HTMLDivElement>(null);
    const settingsDrag = useRef<{ mouseX: number; mouseY: number; left: number; top: number } | null>(null);
    const suggestions = [useValue(suggestion0$), useValue(suggestion1$),
        useValue(suggestion2$), useValue(suggestion3$), useValue(suggestion4$)].filter(Boolean);
    const { translate } = useLocalization();
    const t = useText();
    const styleName = (key: string) => translate(
        `Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[${key}]`) ?? key;
    const selectedStyle = namingStyles.find(style => style.value === namingStyle) ?? namingStyles[0];
    const sourceName = customMode === 1 ? t("CustomSource") : customMode === 2
        ? t("MixedSource") : styleName(selectedStyle.key);
    const countryStyles = namingStyles.map(style => ({ value: style.value, label: styleName(style.key) }));
    const sourceItems = [{ value: -1, label: t("CustomSource") }, ...countryStyles];
    const districtItems = [{ value: -1, label: t("UseGeneralStyle") }, ...countryStyles];
    const themeItems = [
        { value: 0, label: t("ThemeStandard") },
        { value: 1, label: t("ThemeHarbor") },
        { value: 2, label: t("ThemeIndustry") },
    ];

    const districtDropdown = (id: string, districtName: string, selected: number,
        items: { value: number; label: string }[], action: "setDistrictStyle" | "setDistrictTheme") => {
        const label = items.find(item => item.value === selected)?.label ?? items[0].label;
        return <NameSourceDropdown key={`${id}:${action}`} label={label}
            normalSize={normalSize} portalHost={portalHost}
            hint={districtName ? `${districtName} · ${label}` : label}
            items={items} selected={selected}
            onSelect={value => trigger(group, action, id, value)} />;
    };
    const scanModes = [t("ScanGameOnly"), t("ScanNonMatching"), t("ScanAll")];
    const renameMode = existingMode === 2;
    const confirmationScope = useMemo(() => ({}), [existingMode, overwriteNames, numberRamps,
        namingStyle, customMode, exclusionsEnabled, excludedCount, count, selectedDistrict,
        selectedDistrictStyle, selectedDistrictTheme, districts, optionsWindow, canScanCity]);
    const scanHint = `${t("ConfirmScan")} ${scanModes[existingMode] ?? ""}`;

    useEffect(() => {
        openBesideInfo = footer => setContextAnchor({ footer, initial: getInfoBounds(footer) });
        return () => { openBesideInfo = undefined; };
    }, []);
    useLayoutEffect(() => {
        if (!open || !show || menuOpen || !contextAnchor || !portalHost) return;

        let frame = 0;
        let previous: WindowPosition | undefined;
        const deadline = Date.now() + 500;
        const measure = () => {
            const panel = contextRef.current?.getBoundingClientRect();
            if (!panel) return;

            const waiting = Date.now() < deadline;
            let position = draggedInfoPosition;
            if (waiting && (panel.width <= 0 || panel.height <= 0)) {
                frame = window.requestAnimationFrame(measure);
                return;
            }

            if (!position) {
                const { footer, initial } = contextAnchor;
                const bounds = document.body.contains(footer) ? getInfoBounds(footer) ?? initial : initial;
                if (!bounds && waiting) {
                    frame = window.requestAnimationFrame(measure);
                    return;
                }
                const anchor = bounds ?? footer.getBoundingClientRect();
                const gap = 24 * (panel.width / (normalSize ? 348 : 304));
                const right = anchor.right + gap;
                const left = right + panel.width <= window.innerWidth - 8
                    ? right : anchor.left - panel.width - gap;
                position = { left, top: anchor.top };

                // Keep the panel hidden until the native window stops moving.
                if (waiting && (anchor.width <= 0 || anchor.height <= 0 || !previous ||
                    Math.abs(previous.left - left) > 0.5 || Math.abs(previous.top - anchor.top) > 0.5)) {
                    previous = position;
                    frame = window.requestAnimationFrame(measure);
                    return;
                }
            }

            const next = clampWindow(position, panel);
            setContextPosition(current => current?.left === next.left && current.top === next.top
                ? current : next);
        };

        measure();
        return () => { if (frame) window.cancelAnimationFrame(frame); };
    }, [open, show, menuOpen, contextAnchor, normalSize, portalHost, selectedDistrict]);
    // Measure the mounted windows in screen pixels so UI scaling and the
    // main panel's current drag position are respected on every opening.
    useLayoutEffect(() => {
        if (!optionsWindow || !open || !show || menuOpen) return;
        const panel = mainContentRef.current?.closest(`.${styles.panel}`);
        const settings = settingsRef.current;
        if (!panel || !settings) return;
        const main = panel.getBoundingClientRect();
        const width = settings.getBoundingClientRect().width;
        const margin = 8;
        const gap = 20 * (main.width / (normalSize ? 348 : 304));
        const right = main.right + gap;
        const left = right + width <= window.innerWidth - margin
            ? right : main.left - gap - width;
        setSettingsPosition({
            left: Math.max(margin, Math.min(window.innerWidth - width - margin, left)),
            // Keep the headers aligned; the existing maxHeight/scrolling
            // handles settings content below the bottom of the screen.
            top: Math.max(margin, Math.min(window.innerHeight - 160 - margin, main.top))
        });
        settingsDrag.current = null;
    }, [optionsWindow, open, show, menuOpen, normalSize, contextAnchor, contextPosition, portalHost]);
    useLayoutEffect(() => {
        if (menuOpen && open)
            trigger(group, "close");

        if (!open || !show || menuOpen) {
            setContextAnchor(null);
            setContextPosition(null);
            setOptionsWindow(null);
            settingsDrag.current = null;
        }
    }, [open, show, menuOpen]);
    useEffect(() => {
        if (optionsWindow !== "districts" || !open || !show || menuOpen) return;
        trigger(group, "setDistrictsOpen", 1);
        return () => trigger(group, "setDistrictsOpen", 0);
    }, [optionsWindow, open, show, menuOpen]);
    useEffect(() => {
        const move = (event: MouseEvent) => {
            const drag = settingsDrag.current;
            if (!drag) return;
            const bounds = settingsRef.current?.getBoundingClientRect();
            const width = bounds?.width ?? 340;
            const height = bounds?.height ?? 400;
            setSettingsPosition({
                left: Math.max(8, Math.min(window.innerWidth - width - 8,
                    drag.left + event.clientX - drag.mouseX)),
                top: Math.max(8, Math.min(window.innerHeight - height - 8,
                    drag.top + event.clientY - drag.mouseY))
            });
        };
        const stop = () => { settingsDrag.current = null; };
        window.addEventListener("mousemove", move);
        window.addEventListener("mouseup", stop);
        return () => {
            window.removeEventListener("mousemove", move);
            window.removeEventListener("mouseup", stop);
        };
    }, []);
    if (!show || !open || menuOpen) return null;

    const closePanel = () => {
        setOptionsWindow(null);
        trigger(group, "close");
    };
    const panelContent = (
            <div ref={mainContentRef} className={styles.content}>
                <div className={styles.styleRow}>
                    <span className={styles.label}>{t("GeneralNamingStyle")}</span>
                    <NameSourceDropdown label={sourceName} hint={t("NamingStyleHint")} normalSize={normalSize} portalHost={portalHost}
                        items={sourceItems} selected={customMode === 1 ? -1 : customMode === 0 ? namingStyle : -2}
                        onSelect={value => value === -1 ? trigger(group, "setCustomMode", 1)
                            : trigger(group, "setNamingStyle", value)} />
                    <Tooltip tooltip={t("SettingsTitle")}>
                        <button className={styles.gearButton} type="button"
                            aria-label={t("SettingsTitle")} aria-expanded={optionsWindow !== null}
                            onClick={() => {
                                setOptionsWindow(value => value === "settings" ? null : "settings");
                            }}>
                            <svg viewBox="0 0 24 24" className={styles.gearIcon}
                                fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
                                <path d="M12 3l1.7 2.1 2.6-.4.9 2.5 2.6.8-.5 2.6 1.6 2-1.6 2 .5 2.6-2.6.8-.9 2.5-2.6-.4L12 22l-1.7-2.1-2.6.4-.9-2.5-2.6-.8.5-2.6L3 12l1.7-2-.5-2.6 2.6-.8.9-2.5 2.6.4L12 3z"/>
                                <circle cx="12" cy="12" r="3.1" />
                            </svg>
                        </button>
                    </Tooltip>
                </div>
                {selectedDistrict && <>
                    <div className={`${styles.styleRow} ${styles.districtStyleRow}`}>
                        <span className={styles.label}>{t("DistrictCountry")}</span>
                        {districtDropdown(selectedDistrict, selectedDistrictName, selectedDistrictStyle,
                            districtItems, "setDistrictStyle")}
                    </div>
                    <div className={`${styles.styleRow} ${styles.districtStyleRow}`}>
                        <span className={styles.label}>{t("DistrictTheme")}</span>
                        {districtDropdown(selectedDistrict, selectedDistrictName, selectedDistrictTheme,
                            themeItems, "setDistrictTheme")}
                    </div>
                </>}
                {hasRoad ? <>
                    <div className={styles.compactLabel}>{t("CurrentName")}</div>
                    <div className={styles.currentName}>{roadName}</div>
                    <div className={styles.compactLabel}>{t("Suggestions")}</div>
                    {suggestions.length > 0 ? suggestions.map(name =>
                        <Tooltip key={`${token}:${name}`} tooltip={t("ApplyHint")}>
                            <button className={styles.suggestion} onClick={() => trigger(group, "apply", token, name)}>
                                <span>{name}</span><span className={styles.apply}>{t("Apply")}</span>
                            </button>
                        </Tooltip>) : <div className={styles.hint}>{t(excludedCount > 0 ? "ExclusionsUnavailable" : "NoSuggestions")}</div>}
                    <button className={styles.button + " " + styles.fullButton}
                        onClick={() => trigger(group, "refresh")}>{t("Refresh")}</button>
                </> : !selectedDistrict && <div className={styles.hint}>{t("SelectRoadOrDistrict")}</div>}
                {message && <div className={styles.message}>{translate(message) ?? message}</div>}
                <div className={`${styles.scanSection} ${styles.scanActions}`}>
                    <ScanButton action="city" label={t(renameMode ? "RenameAll" : "CheckExisting")}
                        hint={scanHint} disabled={!canScanCity} run={() => trigger(group, "scanExisting")} />
                    {selectedDistrict && <ScanButton action="selected-district" label={t("OnlyDistrict")}
                        hint={scanHint} run={() => trigger(group, "scanDistrict", selectedDistrict)}
                        description={selectedDistrictName ? `${t("OnlyDistrict")} · ${selectedDistrictName}` : t("OnlyDistrict")} />}
                </div>
            </div>
    );

    return <ScanConfirmation scope={confirmationScope}>
        <div ref={setPortalHost} className={styles.gamePortalLayer} />
        {contextAnchor ? portalHost && createPortal(
            <div ref={contextRef} className={`${styles.settingsFloating} ${styles.panel} ${styles.contextFloating} ${sizeClass}`}
                style={{
                    opacity: contextPosition ? undefined : 0,
                    pointerEvents: contextPosition ? undefined : "none",
                    left: contextPosition?.left ?? 8,
                    top: contextPosition?.top ?? 8,
                    maxHeight: Math.max(0, window.innerHeight - (contextPosition?.top ?? 8) - 8)
                }}
                onMouseDown={event => event.stopPropagation()}
                onClick={event => event.stopPropagation()}>
                <div className={styles.windowHeader} onMouseDown={startContextDrag}>
                    <span className={styles.windowTitle}>{t("Title")}</span>
                    <button type="button" className={styles.settingsClose} aria-label={t("Cancel")}
                        onMouseDown={event => event.stopPropagation()} onClick={closePanel}>
                        <svg viewBox="0 0 24 24" className={styles.closeIcon}>
                            <path d="M5 5l14 14M19 5L5 19" fill="none" stroke="currentColor"
                                strokeWidth="4" strokeLinecap="round" />
                        </svg>
                    </button>
                </div>
                {panelContent}
            </div>, portalHost) :
            <Panel className={`${styles.panel} ${sizeClass}`} draggable initialPosition={{ x: 0.65, y: 0.2 }}
                theme={{ titleBar: styles.windowHeader, title: styles.windowTitle }}
                header={t("Title")} onClose={closePanel}>
                {panelContent}
            </Panel>}
        {optionsWindow && portalHost && <SettingsErrorBoundary onDismiss={() => setOptionsWindow(null)}>{createPortal(
            <div key={optionsWindow} ref={settingsRef} className={`${styles.settingsFloating} ${optionsWindow === "districts" ? styles.districtsFloating : ""} ${sizeClass}`}
            style={{
                left: settingsPosition.left,
                top: settingsPosition.top,
                maxHeight: Math.max(160, window.innerHeight - settingsPosition.top - 8)
            }}
            onMouseDown={event => event.stopPropagation()}
            onClick={event => event.stopPropagation()}>
            <div className={styles.windowHeader}
                onMouseDown={event => {
                    if (event.button !== 0) return;
                    const rect = settingsRef.current?.getBoundingClientRect();
                    if (!rect) return;
                    settingsDrag.current = {
                        mouseX: event.clientX, mouseY: event.clientY,
                        left: rect.left, top: rect.top
                    };
                    event.preventDefault();
                    event.stopPropagation();
                }}>
                <span className={styles.windowTitle}>{t(optionsWindow === "districts" ? "Districts" : "SettingsTitle")}</span>
                <button type="button" className={styles.settingsClose}
                    aria-label={t("Cancel")} onMouseDown={event => event.stopPropagation()}
                    onClick={() => {
                        settingsDrag.current = null;
                        setOptionsWindow(optionsWindow === "districts" ? "settings" : null);
                    }}>
                    <svg viewBox="0 0 24 24" className={styles.closeIcon}>
                        <path d="M5 5l14 14M19 5L5 19" fill="none" stroke="currentColor"
                            strokeWidth="4" strokeLinecap="round" />
                    </svg>
                </button>
            </div>
            {optionsWindow === "districts" ? <div className={`${styles.settingsContent} ${styles.districtsContent}`}>
                <div className={styles.districtRow}>
                    <span className={styles.compactLabel}>{t("District")}</span>
                    <span className={`${styles.compactLabel} ${styles.districtCountry}`}>{t("DistrictCountry")}</span>
                    <span className={`${styles.compactLabel} ${styles.districtTheme}`}>{t("DistrictTheme")}</span>
                    <span />
                </div>
                {districts.length > 0 ? districts.map(district => (
                    <div className={styles.districtRow} key={district.id}>
                        <span className={styles.districtName}>{district.name}</span>
                        <div className={styles.districtCountry}>
                            {districtDropdown(district.id, district.name, district.style, districtItems, "setDistrictStyle")}
                        </div>
                        <div className={styles.districtTheme}>
                            {districtDropdown(district.id, district.name, district.theme, themeItems, "setDistrictTheme")}
                        </div>
                        <div className={styles.districtAction}>
                            <ScanButton action={`district-${district.id}`} label={t(renameMode ? "RenameShort" : "CheckShort")}
                                hint={scanHint} run={() => trigger(group, "scanDistrict", district.id)}
                                description={`${t(renameMode ? "RenameShort" : "CheckShort")} · ${district.name}`} />
                        </div>
                    </div>
                )) : <div className={styles.hint}>{t("NoDistricts")}</div>}
                {districts.length > 0 && <div className={styles.scanSection}>
                    <ScanButton action="all-districts" label={t(renameMode ? "RenameAllDistricts" : "CheckAllDistricts")}
                        hint={scanHint} run={() => trigger(group, "scanAllDistricts")} />
                </div>}
            </div> : <div className={styles.settingsContent}>
                <button type="button" className={`${styles.button} ${styles.fullButton} ${styles.districtsButton}`}
                    onClick={() => setOptionsWindow("districts")}>{t("Districts")}</button>
                <div className={styles.uiSizeRow}>
                    <span>{t("UiSize")}</span>
                    <div className={styles.uiSizeChoices} role="group" aria-label={t("UiSize")}>
                        {[true, false].map(normal => (
                            <button key={String(normal)} type="button" aria-pressed={normalSize === normal}
                                className={`${styles.uiSizeChoice} ${normalSize === normal ? styles.uiSizeSelected : ""}`}
                                onClick={() => trigger(group, "setNormalUiSize", normal ? 1 : 0)}>
                                {t(normal ? "UiNormal" : "UiCompact")}
                            </button>
                        ))}
                    </div>
                </div>
                <div className={styles.sectionTitle}>{t("AutomaticNamingSection")}</div>
                <SettingsToggle checked={numberRamps} label={t("NumberRamps")}
                    onChange={next => trigger(group, "setNumberRamps", next ? 1 : 0)} />
                <SettingsToggle checked={autoNaming} label={t("AutomaticNaming")}
                    onChange={next => trigger(group, "setAutoNaming", next ? 1 : 0)} />
                <div className={styles.settingsSection}>
                    <div className={styles.sectionTitle}>{t("ExistingRoadsSection")}</div>
                    <div className={styles.compactLabel}>{t("ScanMode")}</div>
                    <div className={styles.modeChoices}>
                        {scanModes.map((name, index) =>
                            <button key={index} type="button"
                                aria-pressed={existingMode === index}
                                className={`${styles.modeChoice} ${existingMode === index ? styles.modeSelected : ""}`}
                                onClick={() => {
                                    trigger(group, "setExistingMode", index);
                                                        }}>
                                {name}
                            </button>)}
                    </div>
                    <SettingsToggle checked={overwriteNames} label={t("OverwriteNames")}
                        onChange={next => trigger(group, "setOverwriteNames", next ? 1 : 0)} />
                    <div className={styles.hint}>{t("ScanExplanation")}</div>
                </div>
                <div className={styles.settingsSection}>
                    <div className={styles.sectionTitle}>{t("CustomListsSection")}</div>
                    <div className={styles.compactLabel}>{count > 0 ? `${t("CustomList")} (${count})` : t("NoList")}</div>
                    {listError && <div className={styles.error}>{t("ListError")}</div>}
                    <div className={styles.buttons}>
                        <button className={styles.button} onClick={() => trigger(group, "openFolder")}>{t("OpenFolder")}</button>
                        <button className={styles.button} onClick={() => trigger(group, "reloadList")}>{t("ReloadList")}</button>
                    </div>
                    <SettingsToggle checked={exclusionsEnabled} label={t("UseExclusions")}
                        onChange={next => trigger(group, "setExclusions", next ? 1 : 0)} />
                    <div className={styles.compactLabel}>{excludedCount > 0
                        ? `${t("ExclusionList")} (${excludedCount})` : t("NoExclusions")}</div>
                    {exclusionError && <div className={styles.error}>{t("ListError")}</div>}
                    <div className={styles.buttons}>
                        <button className={styles.button} onClick={() => trigger(group, "reloadExclusions")}>{t("ReloadExclusions")}</button>
                        <button className={styles.button} disabled={!exclusionsEnabled || excludedCount === 0}
                            onClick={() => trigger(group, "removeExclusions")}>{t("RemoveExclusions")}</button>
                    </div>
                </div>
            </div>}
        </div>, portalHost)}</SettingsErrorBoundary>}
    </ScanConfirmation>;
}

const extendSelectedInfoActions = (sections: Record<string, ComponentType<ActionsSection>>) => {
    const key = "Game.UI.InGame.ActionsSection";
    const Actions = sections[key];
    if (Actions)
        sections[key] = (props: ActionsSection) => <SelectedInfoActions Actions={Actions} {...props} />;
    return sections;
};

const register: ModRegistrar = registry => {
    // This export is a component map, although the registry typings describe only component exports.
    registry.extend(
        "game-ui/game/components/selected-info-panel/selected-info-sections/selected-info-sections.tsx",
        "selectedInfoSectionComponents",
        extendSelectedInfoActions as unknown as ModuleRegistryExtend
    );
    let nativeLauncherClass = "";
    try {
        const path = "game-ui/common/input/button/floating-icon-button.module.scss";
        const classes = registry.registry?.get(path)?.classes ?? registry.get(path, "classes");
        nativeLauncherClass = typeof classes?.button === "string" ? classes.button.trim() : "";
    } catch { }
    registry.append("GameTopRight", () => <Launcher nativeLauncherClass={nativeLauncherClass} />);
    registry.append("Game", RoadNamesPanel);
};
export default register;

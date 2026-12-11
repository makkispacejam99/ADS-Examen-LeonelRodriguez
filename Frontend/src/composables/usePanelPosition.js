import { nextTick, onMounted, onUnmounted, ref } from "vue";

export function usePanelPosition({ isOpen, trigger, panel, matchWidth = false, width = 0 }) {
    const style = ref({});

    function updatePosition() {
        if (!isOpen.value || !trigger.value) {
            return;
        }

        const rect = trigger.value.getBoundingClientRect();
        const panelWidth = matchWidth ? rect.width : (width || panel.value?.offsetWidth || rect.width);
        const panelHeight = panel.value?.offsetHeight || 300;
        const margin = 12;
        const openUp = rect.bottom + panelHeight + margin > window.innerHeight && rect.top > panelHeight;
        const left = Math.max(margin, Math.min(rect.left, window.innerWidth - panelWidth - margin));

        style.value = {
            position: "fixed",
            left: `${left}px`,
            top: openUp ? "auto" : `${rect.bottom + 6}px`,
            bottom: openUp ? `${window.innerHeight - rect.top + 6}px` : "auto",
            width: matchWidth ? `${rect.width}px` : undefined,
            zIndex: 90
        };
    }

    async function refreshPosition() {
        await nextTick();
        updatePosition();
    }

    onMounted(() => {
        window.addEventListener("scroll", updatePosition, true);
        window.addEventListener("resize", updatePosition);
    });

    onUnmounted(() => {
        window.removeEventListener("scroll", updatePosition, true);
        window.removeEventListener("resize", updatePosition);
    });

    return { panelStyle: style, refreshPosition };
}

<script setup>
defineProps({
    label: {
        type: String,
        default: "Preparando tu espacio..."
    }
});
</script>

<template>
    <div class="tab-loader" role="status" aria-live="polite">
        <svg class="tab-loader__art" viewBox="0 0 160 64" aria-hidden="true">
            <defs>
                <linearGradient id="tab-loader-gold" x1="0" y1="0" x2="1" y2="0">
                    <stop offset="0%" stop-color="var(--palette-taupe)" stop-opacity="0.25" />
                    <stop offset="45%" stop-color="var(--palette-gold)" />
                    <stop offset="100%" stop-color="var(--palette-gold)" stop-opacity="0.15" />
                </linearGradient>
            </defs>

            <path class="strand strand--one"
                  d="M6 20 C 30 2, 52 38, 78 20 S 122 2, 154 20"
                  stroke="url(#tab-loader-gold)" />
            <path class="strand strand--two"
                  d="M6 32 C 30 14, 52 50, 78 32 S 122 14, 154 32"
                  stroke="url(#tab-loader-gold)" />
            <path class="strand strand--three"
                  d="M6 44 C 30 26, 52 62, 78 44 S 122 26, 154 44"
                  stroke="url(#tab-loader-gold)" />
        </svg>

        <p class="tab-loader__label">{{ label }}</p>
        <p class="tab-loader__hint">Peinando los datos, un momento...</p>
    </div>
</template>

<style scoped>
    .tab-loader {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 0.2rem;
        padding: 2.6rem 1.25rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background-color: var(--surface-card);
        box-shadow: var(--card-shadow);
        backdrop-filter: blur(14px) saturate(130%);
        -webkit-backdrop-filter: blur(14px) saturate(130%);
        animation: tab-loader-in 0.4s ease both;
    }

    .tab-loader__art {
        width: min(190px, 70%);
        height: auto;
        margin-bottom: 0.5rem;
    }

    .strand {
        fill: none;
        stroke-width: 3.4;
        stroke-linecap: round;
        stroke-dasharray: 210;
        stroke-dashoffset: 210;
        animation: strand-draw 2.6s ease-in-out infinite;
    }

    .strand--two {
        animation-delay: 0.18s;
    }

    .strand--three {
        animation-delay: 0.36s;
    }

    .tab-loader__label {
        margin: 0;
        font-family: var(--font-display);
        font-style: italic;
        font-size: 1.15rem;
        font-weight: 600;
        color: var(--text-primary);
        background: linear-gradient(100deg,
                var(--text-primary) 20%,
                color-mix(in srgb, var(--accent-primary) 88%, var(--text-primary)) 45%,
                var(--text-primary) 70%);
        background-size: 220% 100%;
        -webkit-background-clip: text;
        background-clip: text;
        -webkit-text-fill-color: transparent;
        animation: loader-shimmer 2.4s ease-in-out infinite;
    }

    .tab-loader__hint {
        margin: 0;
        font-size: 0.8rem;
        color: var(--text-secondary);
    }

    @keyframes strand-draw {
        0% {
            stroke-dashoffset: 210;
            opacity: 0.35;
        }

        45% {
            stroke-dashoffset: 0;
            opacity: 1;
        }

        100% {
            stroke-dashoffset: -210;
            opacity: 0.35;
        }
    }

    @keyframes loader-shimmer {
        0%,
        100% {
            background-position: 120% 0;
        }

        50% {
            background-position: -20% 0;
        }
    }

    @keyframes tab-loader-in {
        from {
            opacity: 0;
            transform: translateY(6px);
        }

        to {
            opacity: 1;
            transform: none;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .tab-loader,
        .strand,
        .tab-loader__label {
            animation: none;
        }

        .strand {
            stroke-dashoffset: 0;
        }

        .tab-loader__label {
            -webkit-text-fill-color: var(--text-primary);
        }
    }
</style>

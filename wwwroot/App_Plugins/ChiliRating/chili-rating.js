import { LitElement, html, css } from '@umbraco-cms/backoffice/external/lit';
import { UmbChangeEvent } from '@umbraco-cms/backoffice/event';

const LABELS = ['Inte stark', 'Mild', 'Medelstark', 'Stark'];

class NapoliChiliRatingElement extends LitElement {
    static properties = {
        value: { type: Number },
        _hover: { state: true }
    };

    constructor() {
        super();
        this.value = 0;
        this._hover = 0;
    }

    #select(level) {
        // Klicka på samma chili igen för att nollställa
        this.value = this.value === level ? 0 : level;
        this.dispatchEvent(new UmbChangeEvent());
    }

    render() {
        const current = this._hover || this.value || 0;

        return html`
            <div class="chilis" @mouseleave=${() => (this._hover = 0)}>
                ${[1, 2, 3].map(level => html`
                    <button
                        type="button"
                        class=${level <= current ? 'on' : ''}
                        title=${LABELS[level]}
                        aria-label=${`Styrka ${level} av 3`}
                        @mouseenter=${() => (this._hover = level)}
                        @click=${() => this.#select(level)}>🌶️</button>
                `)}
                <span class="label">${LABELS[current]}</span>
            </div>
        `;
    }

    static styles = css`
        .chilis {
            display: flex;
            align-items: center;
            gap: 4px;
        }
        button {
            font-size: 1.8rem;
            background: none;
            border: none;
            cursor: pointer;
            padding: 2px;
            filter: grayscale(1);
            opacity: 0.35;
            transition: transform 0.15s, filter 0.15s, opacity 0.15s;
        }
        button.on {
            filter: none;
            opacity: 1;
        }
        button:hover {
            transform: scale(1.2);
        }
        .label {
            margin-left: 10px;
            color: #666;
        }
    `;
}

// Registrera elementet en gång (namnet matchar "elementName" i umbraco-package.json)
if (!customElements.get('napoli-chili-rating')) {
    customElements.define('napoli-chili-rating', NapoliChiliRatingElement);
}
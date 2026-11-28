/* The server remains authoritative; these selections do not reserve seats. */
class SeatSelection {
    constructor(seats, booked, selected) {
        this.seats = [...new Set(seats)];
        this.booked = new Set(booked);
        this.selected = [...selected];
        this.parts = new Map(this.seats.map(s => [s, /^([1-9]\d*)([A-Z]+)$/.exec(s)]));
        this.rows = [...new Set([...this.parts.values()].filter(Boolean).map(p => p[1]))].sort((a, b) => Number(a) - Number(b));
        this.columns = [...new Set([...this.parts.values()].filter(Boolean).map(p => p[2]))].sort();
    }
    available(seat, passenger) {
        return this.seats.includes(seat) && !this.booked.has(seat)
            && !this.selected.some((s, i) => i !== passenger && s === seat);
    }
    choose(passenger, seat) {
        if (seat && !this.available(seat, passenger)) return false;
        this.selected[passenger] = seat;
        return true;
    }
    candidates(passenger, row = '', column = '') {
        return this.seats.filter(s => {
            const p = this.parts.get(s);
            return p && (!row || p[1] === row) && (!column || p[2] === column) && this.available(s, passenger);
        });
    }
}

if (typeof module !== 'undefined') module.exports = { SeatSelection };
if (typeof document !== 'undefined') (() => {
    const data = document.getElementById('seat-map-data');
    if (!data) return;
    for (const leg of JSON.parse(data.textContent)) {
        const map = document.querySelector(`[data-seat-map][data-leg="${leg.leg}"]`);
        if (!map) continue;
        const cards = [...document.querySelectorAll(`[data-seat-choice][data-leg="${leg.leg}"]`)];
        const controls = cards.map(card => ({
            card, hidden: card.querySelector('[data-seat-value]'),
            row: card.querySelector('[data-seat-row]'), column: card.querySelector('[data-seat-column]'),
            feedback: card.querySelector('[data-seat-feedback]')
        }));
        const state = new SeatSelection(leg.seats, leg.booked, controls.map(c => c.hidden.value));
        const active = map.querySelector('[data-seat-passenger]');
        const grid = map.querySelector('[data-seat-grid]');
        controls.forEach(c => {
            const p = /^([1-9]\d*)([A-Z]+)$/.exec(c.hidden.value);
            c.rowValue = p?.[1] || ''; c.columnValue = p?.[2] || '';
        });
        function options(select, values, current, allowed, placeholder) {
            select.replaceChildren(new Option(placeholder, ''));
            for (const value of new Set([...values, ...(current ? [current] : [])])) {
                const option = new Option(value, value);
                option.disabled = !allowed(value);
                select.add(option);
            }
            select.value = current;
        }
        function render() {
            controls.forEach((c, i) => {
                options(c.column, state.columns, c.columnValue,
                    col => state.candidates(i, c.rowValue, col).length > 0, 'Chọn cột');
                options(c.row, state.rows, c.rowValue,
                    row => state.candidates(i, row, c.columnValue).length > 0, 'Chọn hàng');
                c.hidden.value = state.selected[i];
                const candidate = state.selected[i] || (c.rowValue && c.columnValue ? c.rowValue + c.columnValue : '');
                const invalid = !!candidate && !state.available(candidate, i);
                const message = invalid ? `Ghế ${candidate} không còn hợp lệ hoặc đã được chọn. Hãy chọn lại.`
                    : state.selected[i] ? `Đang chọn ${state.selected[i]} · Chưa giữ chỗ` : 'Chọn cột và hàng, hoặc bấm ghế trên sơ đồ.';
                c.feedback.textContent = message;
                c.feedback.classList.toggle('invalid', invalid);
                c.column.setCustomValidity(invalid ? message : '');
                c.row.setCustomValidity(invalid ? message : '');
            });
            grid.replaceChildren();
            grid.style.gridTemplateColumns = `28px repeat(${state.columns.length}, minmax(44px, 1fr))`;
            grid.append(document.createElement('span'));
            for (const col of state.columns) {
                const label = document.createElement('span'); label.className = 'seat-col-label'; label.textContent = col; grid.append(label);
            }
            for (const row of state.rows) {
                const label = document.createElement('span'); label.className = 'seat-row-label'; label.textContent = row; grid.append(label);
                for (const col of state.columns) {
                    const seat = row + col;
                    if (!state.seats.includes(seat)) {
                        const absent = document.createElement('span'); absent.className = 'seat-absent'; absent.textContent = '—'; grid.append(absent); continue;
                    }
                    const passenger = Number(active.value);
                    const owner = state.selected.findIndex(s => s === seat);
                    const status = state.booked.has(seat) ? 'booked' : owner === passenger ? 'current' : owner >= 0 ? 'other' : 'available';
                    const description = status === 'booked' ? 'Đã được đặt' : status === 'available' ? 'Ghế trống'
                        : `Hành khách ${owner + 1} đang chọn, chưa giữ chỗ`;
                    const button = document.createElement('button');
                    button.type = 'button'; button.className = `seat-button ${status}`;
                    button.textContent = seat; button.dataset.seat = seat;
                    button.disabled = status === 'booked' || status === 'other';
                    button.setAttribute('aria-label', `${seat}: ${description}`);
                    button.setAttribute('aria-pressed', String(status === 'current')); button.title = description;
                    button.addEventListener('click', () => {
                        const chosen = state.selected[passenger] === seat ? '' : seat;
                        if (!state.choose(passenger, chosen)) return;
                        controls[passenger].rowValue = chosen ? row : '';
                        controls[passenger].columnValue = chosen ? col : '';
                        render();
                        [...grid.querySelectorAll('button')].find(b => b.dataset.seat === seat)?.focus({ preventScroll: true });
                    });
                    grid.append(button);
                }
            }
        }
        controls.forEach((c, i) => {
            const change = () => {
                c.rowValue = c.row.value; c.columnValue = c.column.value;
                // Clear the old temporary choice before validating the new pair.
                state.choose(i, '');
                const candidate = c.rowValue && c.columnValue ? c.rowValue + c.columnValue : '';
                if (candidate) state.choose(i, candidate);
                active.value = String(i); render();
            };
            c.row.addEventListener('change', change); c.column.addEventListener('change', change);
            c.card.addEventListener('focusin', () => {
                if (active.value !== String(i)) { active.value = String(i); render(); }
            });
        });
        active.addEventListener('change', render);
        render();
    }
})();

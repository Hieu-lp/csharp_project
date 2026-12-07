const assert = require('node:assert/strict');
const { SeatSelection } = require('../../src/FlightBooking.Web/wwwroot/js/seat-selection.js');
const seats = ['1A','1B','1C','1D','1E','1F','2A'];
let count = 0;
const check = (value) => { assert.ok(value); count++; };
for (let n = 1; n <= 3; n++) {
    const s = new SeatSelection(seats, ['1A'], Array(n).fill(''));
    check(s.rows.join() === '1,2' && s.columns.length === 6);
    check(!s.available('2B', 0) && !s.available('1A', 0));
    check(s.candidates(0, '1').includes('1B'));
    check(s.candidates(0, '', 'A').join() === '2A');
    for (let p = 0; p < n; p++) check(s.choose(p, `1${'BCD'[p]}`));
    check(s.selected.length === n && s.selected[0] === '1B');
    if (n > 1) {
        check(!s.choose(1, '1B') && s.selected[1] === '1C');
        check(s.choose(0, '2A') && s.available('1B', 1));
        check(s.choose(1, '1B'));
    }
    check(!s.choose(0, '99Z'));
    check(s.choose(0, '') && s.available('2A', 0));
}
const stale = new SeatSelection(seats, ['1A'], ['1A','1B']);
check(!stale.available(stale.selected[0], 0) && stale.selected[0] === '1A');
check(stale.choose(0, '2A') && stale.selected[1] === '1B');
const outbound = new SeatSelection(seats, [], ['1B']);
const inbound = new SeatSelection(seats, [], ['']);
check(inbound.choose(0, '1B') && outbound.selected[0] === '1B');
console.log(`PASS: ${count} manual-seat checks (no SQL)`);

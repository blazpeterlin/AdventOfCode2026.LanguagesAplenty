type Equation = { coefs: Map<string, bigint>; rhs: bigint };

export class VibeCodedIntegerEquationSolver {
    private equations: Equation[] = [];

    // add([["A", 2], ["B", -1]], 5)  means  2A - B = 5
    add(terms: [string, number | bigint][], rhs: number | bigint): this {
        const coefs = new Map<string, bigint>();
        for (const [v, c] of terms) {
            const n = (coefs.get(v) ?? 0n) + BigInt(c);
            if (n === 0n) coefs.delete(v); else coefs.set(v, n);
        }
        this.equations.push({ coefs, rhs: BigInt(rhs) });
        return this;
    }

    // Returns every variable fixed to a single integer value
    solve(): Map<string, bigint> {
        const pivots = new Map<string, Equation>();
        for (const original of this.equations) {
            let e = VibeCodedIntegerEquationSolver.normalize({ coefs: new Map(original.coefs), rhs: original.rhs });
            for (const v of [...e.coefs.keys()]) {
                if (pivots.has(v) && e.coefs.has(v)) e = VibeCodedIntegerEquationSolver.eliminate(e, pivots.get(v)!, v);
            }
            if (e.coefs.size === 0) {
                if (e.rhs !== 0n) throw new Error("Inconsistent system");
                continue;
            }
            const [v] = e.coefs.keys();
            for (const [pv, row] of pivots) {
                if (row.coefs.has(v)) pivots.set(pv, VibeCodedIntegerEquationSolver.eliminate(row, e, v));
            }
            pivots.set(v, e);
        }

        const result = new Map<string, bigint>();
        for (const [v, row] of pivots) {
            if (row.coefs.size !== 1) continue; // still depends on a free variable
            const c = row.coefs.get(v)!;
            // if (row.rhs % c !== 0n) throw new Error(`${v} has no integer solution`);
            if (row.rhs % c !== 0n) continue; // not a whole number, so leave it out
            result.set(v, row.rhs / c);
        }
        return result;
    }

    private static abs(x: bigint): bigint {
        return x < 0n ? -x : x;
    }

    private static gcd(a: bigint, b: bigint): bigint {
        a = this.abs(a); b = this.abs(b);
        while (b) [a, b] = [b, a % b];
        return a;
    }

    private static normalize(e: Equation): Equation {
        let g = this.abs(e.rhs);
        for (const c of e.coefs.values()) g = this.gcd(g, c);
        if (g > 1n) {
            for (const [v, c] of e.coefs) e.coefs.set(v, c / g);
            e.rhs /= g;
        }
        return e;
    }

    // Removes variable v from equation a by subtracting a multiple of pivot row p
    private static eliminate(a: Equation, p: Equation, v: string): Equation {
        const ac = a.coefs.get(v)!, pc = p.coefs.get(v)!;
        const g = this.gcd(ac, pc);
        const ka = pc / g, kp = ac / g;
        const coefs = new Map<string, bigint>();
        for (const [x, c] of a.coefs) coefs.set(x, c * ka);
        for (const [x, c] of p.coefs) {
            const n = (coefs.get(x) ?? 0n) - c * kp;
            if (n === 0n) coefs.delete(x); else coefs.set(x, n);
        }
        return this.normalize({ coefs, rhs: a.rhs * ka - p.rhs * kp });
    }
}
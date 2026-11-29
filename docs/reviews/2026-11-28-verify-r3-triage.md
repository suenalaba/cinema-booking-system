# Focused verification: r3 triage of `openspec-add-cinema-seat-booking`

- **Date:** 2026-11-28
- **Verifier:** fresh sub-agent (did not author the material or any review round)
- **Scope:** focused verification under D-021. Checks that each r3 triage action is applied correctly and adds no new
  contradiction. This is not a full review round.
- **Severities:** `.claude/skills/adversarial-review/SKILL.md` (D-010)

## Inputs

| File | shasum -a 256 |
|---|---|
| `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r3.md` | `3dc0d9b74d09baea07fb1a6b4f3d78cefa94e894f08bee07aae4726a99860081` |
| `docs/decisions.md` | `8e74d6af72a47f0cebd8a245591531fc795fabaa6a7b20a26f8c112ab3ceb871` |
| `openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md` | `a3b0b618e25860a1ec691c39592066a44a36ab970562a99e69749f80f9d8d560` |
| `openspec/changes/add-cinema-seat-booking/specs/booking/spec.md` | `fb3c2c119eb08837a19ba5b3924d0a778b1fed21a2ccd7dd33de688549594ce8` |
| `openspec/changes/add-cinema-seat-booking/specs/hall/spec.md` | `93524c0135014115c83a4edad640978069eb05e167911dd4f41319b125986319` |
| `openspec/changes/add-cinema-seat-booking/specs/movies/spec.md` | `90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5` |
| `openspec/changes/add-cinema-seat-booking/specs/seat-map/spec.md` | `fccb96bd6d427a141ec8dbed4b0fa4e057aa2658cd4fc6ba7cb273ed6c32c86c` |
| `openspec/changes/add-cinema-seat-booking/specs/showings/spec.md` | `dbbcb86b4695652ee89f8acc31b2130ff0358a83f449fe1e4393b1c2db303615` |
| `openspec/changes/add-cinema-seat-booking/design.md` | `e2d9de1e7456c32a61e544552cc4cb5f75a851c0dc7539cfb89d2997137795fc` |
| `openspec/changes/add-cinema-seat-booking/tasks.md` | `b5d9004e777b88b250403b0e0317b0ee870c1e1a910e18a5e2b9008881c202d1` |
| `docs/requirements.md` | `266bb64b80849f62c35581b9463783e14d4380fa80d3f42b4927a74dff8793df` |
| `CLAUDE.md` | `82493e1da4c441f149edb53a2618bb7159d4ff88a65289f3b8052b6d34db3a87` |
| `tools/generate_conformance_cases.py` | `0279ade2f8f38faf9951e0cd8c00c460e6455f6554d293392471f69baf5a7712` |
| `tools/check_openspec.py` | `3f2d5bada06918930a921be707c43a6161ae48751cb177417022310bcf05bfc4` |
| `conformance/cases/017-more-traps/input.txt` | `6e76915bb19f68af25b8df4628d629be540cb85d3479f6911f5c55c075eef26e` |
| `conformance/cases/017-more-traps/expected-stdout.txt` | `f7c8dd8014f65472b17f2dee83c1a280e6966ab51f204002559482135023683a` |
| `conformance/cases/017-more-traps/expected-exit-code.txt` | `4355a46b19d348dc2f57c046f8ef63d4538ebb936000f3c9ee954a27460dd865` |
| `.claude/skills/adversarial-review/SKILL.md` | `d42f1d43217fe193078662d3944b5faf249d021f205bd9a0fded840a26b79254` |

## Tool runs

```
$ python3 -I tools/check_openspec.py
38 requirements checked: OK                      (exit 0)

$ python3 -I tools/generate_conformance_cases.py <scratchpad>/regen
ok                                               (exit 0)
$ diff -r <scratchpad>/regen conformance/cases && echo IDENTICAL
IDENTICAL                                        (17 cases)
```

Nothing was written into `conformance/cases`.

### Case 017 derived from the spec text alone

I decoded `input.txt` (via `xxd`) and derived each output line from the specs alone. I wrote the bytes with `printf`
and compared them as `xxd` dumps against the committed files. **Result: stdout identical, and the exit code (`31 0a`)
identical.**

| Input line | Expected (spec rule) |
|---|---|
| (banner) | Session Start |
| `hall\t2\t3` | `Hall configured: 2 rows x 3 seats (6 seats).` (tab is whitespace) |
| `add-movie "\x0bUp" 96` | title error (VT is not whitespace, so it isn't trimmed, and it isn't printable) |
| `add-movie " Up" 96` | title error (NBSP is not whitespace and not ASCII) |
| `add-movie " Up\t" 96` | `Movie M1 added: Up (96 min).` |
| `add-movie Heat ٩٠` / `+90` | duration error ×2 (`^[0-9]+$`, ASCII only) |
| `add-showing M١ …` / `M+1 …` | `Error: Movie 'M١' not found.` / `'M+1'` (ID pattern, raw echo) |
| `add-showing M1 2026-12-01 10:00` | `Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36.` |
| `book S1 "\x0bBob" A1` | name error |
| `book S1 Bob A١` / `A+1` | `Error: Invalid seat 'A١'. …` / `'A+1'` |
| `book S1 " Bob\t" A1` | `Booking B1 confirmed: Bob, S1, seats A1.` |
| `movies\r\r\n` | one `\r` removed, then `Error: Unknown command 'movies\r'. …` |
| `E2 82` at EOF, unterminated | one maximal subpart, so one U+FFFD: `Error: Unknown command '�'. …` |
| exit code | `1` (errors occurred) |

### New scenario name mapping

The scenario `Input read failure is fatal` maps to `InputReadFailureIsFatal` under design.md's naming rule. It belongs
to console-session / Session End And Exit Code, which falls under "all other console-session scenarios" →
`SessionTests` in the scenario-to-class table. design.md l.382 defines `SessionTests.InputReadFailureIsFatal`, so the
name and the class agree. I computed the names of all 91 scenarios with the rule: there are no collisions.

## Findings verification

| Finding | Applied correctly? | Notes |
|---|---|---|
| F-01 | Yes | console-session l.267–270: fatal = stdin read failure or another failure outside command processing. Closed or unwritable stdout and SIGINT are platform-defined. New scenario l.272–275. design `Program.Guard` (l.335–336), Main via Guard (l.342), EPIPE note (l.343–344), test l.382–384. The incorrect "IOException → exit 2" sentence is gone. The conformance runner doesn't reach this path, which is consistent with it being outside the byte contract. No contradiction with Incremental Processing or Output Format. |
| F-02 | Yes | tasks 2.2 adds `Formatting`. 3.4 is `SeatMapRenderer` only. `OutputFormatter` appears nowhere outside the reviews. |
| F-03 | Yes | Case 017 covers VT/NBSP titles, VT and tab-trimmed names, tab separators, Unicode and `+` digits in minutes, movie IDs and seats, `\r\r\n`, and truncated UTF-8 at EOF. It is byte-verified above. Minor deviation from the r3 suggestion: Unicode digits are tested in a movie ID (`M١`), not a showing ID (`S١`), and NBSP only in a title. Both use the same rules, so coverage is equivalent. |
| F-04 | Yes | Output Format l.224–225 names the fatal notice as the only stderr exception. See N-03 for the A-19 rationale. |
| F-05 | Yes, with residue | Scenario-to-class table (l.351–365), exact `CinemaServiceTests` list (l.385–392), literal `.editorconfig`/`.gitignore`, and lock files in the layout (l.32) are all present. See N-02. |
| F-06 | Yes | l.394–399: dedicated threads, `new Barrier(threadCount)`, workers catch everything and never assert, and assertions run on the test thread after the joins. |
| F-07 | Yes | l.153–156. |
| F-08 | Yes | `ArgumentParsers.AsciiEqualsIgnoreCase` (l.289–291) delegates to Core `Formatting.AsciiEqualsIgnoreCase` (l.201). It is used for dispatch (l.303–304) and for title uniqueness (l.236). No `OrdinalIgnoreCase` remains. |
| F-09 | Partly | 4.5 now uses the temp dir with `diff -r`. 3.5 (TestHarness, App, Program) comes before the 3.6 command tests. Residue: see N-01. |
| F-10 | Yes | A-05 gives the rationale for 100 and 600, plus alternatives. |
| F-11 | Yes | D-020 records `InvariantGlobalization` and supplements D-009. CLAUDE.md sources table l.21 lists `tools/` (D-018). |

## New issues

| ID | Severity | Location | Issue | Suggested fix |
|---|---|---|---|---|
| N-01 | minor | tasks.md 3.2, 3.3 vs 3.5; design.md l.355, l.357 | The F-09 ordering problem survives for two earlier tasks. design.md says `TokenizerTests` error scenarios and `ArgumentParsersTests` go "via `TestHarness`", but TestHarness/App are created in 3.5, after 3.2/3.3. "Do these in order" still can't be followed literally. There's no effect on the final code. | Move `TestHarness` (and `App`/`Program`, `CommandProcessor` stub) earlier, or move `TokenizerTests` error cases and `ArgumentParsersTests` to 3.6. |
| N-02 | minor | design.md l.385–393 | `CinemaServiceTests` has an "(exact methods)" list, followed by the leftover bullet "direct unit tests of each service method's success and failure paths". The list doesn't cover every method (e.g. `GetHall`, `FindMovie`, `FindBooking`), so the two bullets disagree on whether more tests are required. Agents may produce different test sets, but there's no observable effect. | Delete l.393, or reword it as "The list above is exhaustive." |
| N-03 | minor | docs/requirements.md A-19 | "All output goes to stdout" with rejected alternative "Errors on stderr" doesn't mention the fatal-notice exception that F-04 added to Output Format. It's a rationale document, so there's no behavioural effect. | Append "(except the fatal-failure notice on stderr, see console-session)". |

No blocker or major issues found. The new fatal-failure contract agrees with Output Format, Unexpected Error
Containment, Incremental Processing, design.md (App/Program/tests) and `conformance/run.sh`, which requires empty stderr
and never triggers a fatal path.

## Verdict

**PASS.** All 11 triage actions are present. Ten are fully correct. F-09 is partly applied, with a minor residue. The
three new issues are minor. Case 017 matches the spec byte for byte, the checker passes, and the regenerated cases are
identical to `conformance/cases`.

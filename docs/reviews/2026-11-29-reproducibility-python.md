# Reproducibility: independent Python port (2026-11-29)

**Question (owner instruction 16):** can the exact same functionality be generated from the specs in another language?
**Verdict: YES.** The port matches byte for byte. The minor spec gaps listed below don't affect stdout or exit codes
for anything the contract covers.

## Setup (D-039)
- An independent sub-agent worked in an isolated workspace containing only `test.md`, `openspec/specs/`,
  `conformance/` and `docs/requirements.md`. It had no C# code, no design.md, and no access to the repository.
- It wrote Python 3.12 using the standard library only: 578 lines of implementation and 7 unit tests. It worked from
  the spec text and used the conformance cases only to check its work afterwards. It reports that it never needed a
  case to find out a behaviour.
- The port is kept as evidence in `docs/reviews/2026-11-29-reproducibility-evidence/python/`. It is not a deliverable.
  Run it as `python3 <abs>/cinema.py`, **not** with `python3 -I`: it imports `booking_service` from its own folder.

## Results (re-run independently by the authoring agent)
| Check | Result |
|---|---|
| `sh conformance/run.sh python3 <abs>/cinema.py` | **29 / 29 passed** (first run by the port's author, re-run by the authoring agent) |
| 8 `examples/` scripts, Python vs C# (stdout and exit code) | **8 / 8 byte-identical** |
| Differential fuzz: 300 random scripts (mixed valid and invalid commands, CRLF, tabs, quoting, comments, edge numbers, dates and seats), Python vs C# stdout, stderr and exit code (`differential-fuzz.py`, seed 20261129) | **0 differences** |
| Port's own unit tests (3 concurrency scenarios × 100 trials, error hook, read failure, tty prompt, incremental output) | 7 / 7 OK |

## Spec gaps reported by the port (all minor)
| ID | Where | Gap | Port's choice | Same as C#? |
|---|---|---|---|---|
| G1 | console-session/Help, "Help output" | The scenario's THEN cites lines of conformance case 002 rather than quoting them | Built from the requirement text (padding to 46) | Yes (identical output) |
| G2 | console-session/Unexpected Error Containment | The "implementation-provided test hook" isn't defined, and conformance can't trigger it | A flag set only by tests | Equivalent (design.md uses a `beforeExecute` hook) |
| G3 | console-session/Interactive Prompt | Doesn't explicitly say whether a prompt is printed after `exit` | No prompt after `Goodbye.` (follows from "lines after exit are not read") | Yes |
| G4 | console-session/Session End And Exit Code | "Any other failure outside command processing" is open-ended | Read failures are fatal. Broken pipe and Ctrl-C are left to the platform. | Yes (within the platform-defined carve-out) |
| G5 | console-session/Run Modes | "a directory" is unopenable, but on some platforms opening succeeds and only reading fails, and no explicit check is required | Python fails at open | Yes. design.md: `FileStream` throws on a directory. |
| G6 | — | `app < /` (stdin is a directory) makes Python abort before user code (exit 1) | Platform-defined (standard stream invalid at startup) | Differs, but this is allowed by the D-033/D-036 carve-out |
| G7 | booking/No Double Booking | "Simultaneously" doesn't say how tests achieve it | Barrier, short switch interval, 100 trials, explicit lock | Equivalent |
| G8 | requirements.md NFR-6/7 | These point to the C# design and tasks, which weren't provided | n/a (code quality and README are language-specific) | n/a |

## Assessment
G1, G3 and G5 are wording gaps that both implementations resolved the same way. G2, G4, G6 and G7 are already outside
the byte contract or language-specific by design. G8 is expected, since NFR-6 and NFR-7 are C#-specific. No gap changes
an observable result that conformance checks. Tightening G1, G3 or G5 in the spec text would be a spec change, which
needs owner approval under D-016.

## Triage

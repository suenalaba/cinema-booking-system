# Take-Home Assignment — Variant C

# Cinema Seat Booking

---

## The Brief

Build a system letting customers book seats for a movie showing, ensuring no two customers can ever book the same seat.

The venue is a single, rectangular cinema hall with one screen. The hall is used to show different movie titles at different times. The application needs to let you specify the hall's seating dimensions and define a number of movie titles and showtimes, and it needs to let customers book seats for whichever showing they choose.

*Beyond that, this brief is intentionally vague. That is not an oversight — resolving the ambiguity yourself, and documenting how you resolved it, is part of the assessment.*

## Constraints

- The solution must be a console application — no GUI, no web front end.
- It must run without external infrastructure: no database server, no message broker, no cache server, no third-party service dependency at runtime. If you need persistence or state, use something self-contained (in-memory, an embedded/file-based store, etc.).
- It must run without network connectivity. Network access is assumed available while you build the app and while you run your AI coding agent(s) — for pulling dependencies, packages, or agent calls — but the running application itself must work fully offline.

## What You Must Do

1. Read the brief above. It is the entire specification you will receive — there is no follow-up clarification round.
2. Decide, in writing, what the system actually needs to do. Resolve every ambiguity you find with a stated assumption.
3. Direct an AI coding agent to implement it, using instructions, rules, or skill files you author.
4. Submit the requirements doc, the agent instructions, the resulting code, and a short assumptions note.

## Deliverables

- **Requirements document** — your interpretation of the brief: the assumptions you made, the scope you chose, and why. This is the artifact we read first.
- **Agent instructions** — the actual prompts, system/instruction files, rules files, or skill files you gave your AI coding agent(s). This is a reproducibility test: handed only your requirements document and these instruction files — no code — an agent should be able to rebuild an equivalent submission.
- **Source code** — the resulting implementation, in a runnable state, with build/run instructions.
- **Assumptions & tradeoffs note (~half a page)** — the handful of decisions where you know a reasonable person could have gone another way, and why you went the way you did.

## Some Things Candidates Often Have to Decide Here

(Not an exhaustive list, and not a checklist to satisfy — just illustrative of the kind of gap you're expected to close yourself.)

- How do you prevent two simultaneous requests from both succeeding on the same seat?
- What does the seat map look like, and is it configurable per screen?
- Do showtimes span a single day, or multiple dates?
- Is there pricing, seat categories, or group bookings?
- Can a booking be cancelled or held temporarily before confirmation?
- How is the console app exercised — an interactive prompt loop, or a scripted sequence of commands?

## Logistics

| | |
|---|---|
| **Time allowed** | 1 week (7 calendar days) from receipt |
| **AI agent use** | Required — submissions without agent instructions on file are not evaluated |
| **Language / stack** | Candidate's choice — state and justify it |
| **Runtime form** | Console application — no external infrastructure, no network connectivity required to run |
| **Clarifications** | None will be given — ambiguity is part of the assessment |

## Submission

- You have 1 week (7 calendar days) from receipt of this brief to submit.
- Submit as a single archive or a link to a private repository containing all four deliverables above, clearly labeled.
- Use of an AI coding agent (e.g. Claude Code, Cursor, GitHub Copilot Workspace, or similar) is required, not optional — a submission with no agent instructions on file will not be evaluated.
- Language and stack are your choice. State what you picked and why in the requirements document.
- The brief is intentionally underspecified. Filling the gaps with your own reasonable, stated assumptions is part of what's being assessed — do not ask us to clarify it.

## How This Is Assessed

Evaluation is pass/fail, based on the quality of your instructions, the reproducibility of the code from those instructions, and the code itself — not on matching a hidden 'correct' feature list.

- **Requirement interpretation** — Are the assumptions reasonable, internally consistent, and clearly written down?
- **AI agent direction & reproducibility** — Could another engineer hand your requirements doc and agent instructions to an agent and get an equivalent result?
- **Code quality** — Architecture, tests, idiomatic style, error handling.
- **Completeness vs. stated scope** — Does the code deliver what the candidate's own requirements document promised — not what we imagined?

---

## Additional Note (clarification on step 3)

For (3), specifically on the skill files, you don't need to author your own skill files; you can use anything that you adopt from elsewhere, properly attributed.
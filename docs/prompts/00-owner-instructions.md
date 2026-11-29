# Owner instructions (verbatim, in order)

These are the owner's messages to the coding agent, unedited. They are inputs for reproducing the project.

## 1 — Project kickoff (sent twice; the first send was interrupted)

> I need to build a cinema seat booking system as documented in test.md. In this process, never make assumptions, if you have anything unsure, always clarify first. Each decision then needs to be documented into a MD file. Eventually, from a given set of prompts together with instructions, the exact same set of code needs to be generated. Always spin off a sub-agent to perform an adversarial review of any spec/instruction generated before implementation, after implementation, use another sub-agent to perform an adversarial review as well. This instruction like others all need to be documented into a md or skill which will be used throughout this project.  Firstly, we need to specify a set of functional and non-functional requirements. Please generate an initial set of functional and non functional requirements clarifying any questions you have along the way.

## 2 — Questioning style

> Ask each question interactively, i'll answer, clarify so on and forth like a conversation

## 3 — Answer to "language and stack?"

> C#, .net10 becaue its the LTS

## 4 — Answer to "test framework?"

> xUnit

## 5 — Answer to "assertion library?"

> You can make this decision. The library used should be one where the AI interprets the best

## 6 — Answer to "xUnit v2 or v3?"

> v2

## 7 — Delegation model

> Make minor tooling choices on your own, documenting the reason for your choice and trade-off. As for every other question, regarding functional and non-functional requirement. You can first come up with them, documenting you assumptions. Then spin a subagent to adversarially review the requirement specs. Only ask for clarifications from me, in the event where both agent and sub-agent cannot reach a decision. This should be a rare case. Harness a 3rd independent agent whenever necessary.

## 8 — Process delegation, OpenSpec, cross-language reproducibility

> You can decide on process questions as well. However, everything needs to be spec (like in openspec) and reproducible. Reproducible in the sense that, for the same specs, if coded in a different language (e.g. python) the functionality should be exactly the same.

## 9 — Implementation gate

> only start implementation when i approve the openspec func and non-func requirements

## 10 — Change requests at the first approval gate

> Can the program accept both interactive mode vs file mode? Let user have the option. Also, the showings of the movie time should be in SGT. Make it more explicit. Also, in the agent deliberaiton, every final decision shuld be documented with the why and trade off and presented for review.

## 11 — Mode interpretation confirmed; brief-vs-spec check before approval

> Yes choosing mode at startup like you mentioned. Get an independent agent, compare the requirements specified in test.md against the spec. Review whether the requirements specified in test.md has been fulfilled in the openspecs  before letting me check and approve the implementation.

## 12 — Approval

> I approve the openspec. .net sdk is installed please check.

## 13 — SDK re-check

> .net10 is confirmed to be installed please check again

## 14 — Approval of the post-review spec change

> approve

## 15 — Drift check, edge-case testing, sample inputs

> Spin up a subagent to check that the specs and code don't drift, they must be in sync. Spin another subagent to test the edge cases of the program. And lastly, another subagent should be creating sample input files that can be used on the program as examples on how the program can be used.

## 16 — Reproducibility proof: another language, and a C# re-generation

> Spin a subagent that is independent. From the specs, is it possible to generate the exact same code in another language with the exact same functionality? Another subagent should also be spin to try and replicate the exact same code in C# based on the specs. It should be able to. In other words, the code should be deterministic based on the spec.

## 17 — Final compliance check against the brief

> Now, compare the final output specs+code vs test.md(initial task description file) has everyr equirement been meant). Agent instructions must be present.

## 18 — Determinism definition confirmed

> Identical behavior, same structure is deterministic enough

## 19 — Commit and push

> Commit and push to remote: https://github.com/suenalaba/cinema-booking-system.git

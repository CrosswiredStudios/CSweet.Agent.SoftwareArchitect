# C-Sweet Software Architect

First-party C-Sweet Software Architect agent, version `1.2.2`, built on .NET 10,
`CSweet.Agent.SDK` 5.72.3, Microsoft Agent Framework Harness 1.15.0, and manifest protocol v2.

The agent converts approved product requirements into maintainable system designs, incremental
sprint plans, and developer-ready tickets. Product and Project Managers retain ownership of
outcomes, priority, scope, and approval.

## Workflow

`software-architecture.design.v2` runs a bounded architecture harness. The harness can read the
authoritative business, organization, team, board, sprint, report, and source-conversation context.
It cannot access files, a shell, the web, skills, background agents, automatic approvals, or any
mutation tool. Its only non-read tool submits a typed draft to the hosting process for validation.

The draft covers system boundaries, cohesive component responsibilities, dependency direction,
interfaces, data flows, decisions and alternatives, quality attributes, failure modes, migration,
rollout, rollback, risks, assumptions, requirement traceability, and incremental sprint tickets.
SOLID principles guide applicable component and code boundaries without creating abstractions for
their own sake.

`software-architecture.publish-plan.v2` is separate deterministic C#. It verifies the approved
plan and its hash, creates outcome Epics, Stories beneath those Epics, and Tasks beneath their
Stories, then creates planned sprints and assigns sprint
scope. Junior-ready tickets include ordered implementation guidance, explicit interface and data
behavior, observable acceptance criteria, relevant failure-path verification, rollback, and a
the team-aware estimate policy. Publication requires the approved repository connection, base branch, and first positive
sprint sequence so later plans can append to an existing board deterministically. Ticket
dependencies are resolved to persisted work-item IDs and rejected when they are unknown, cyclic,
or point from an earlier sprint to a later sprint. When a team has multiple Developers or QA
installations, publication deterministically assigns the next ticket to the least-loaded role
member by estimated points, breaking ties by installation ID. Stable keys make publication safe
under at-least-once delivery and partial retries.

The v1 design and publication capabilities remain available for compatibility. New planning uses
the v2 hierarchy: the complete known scope is represented by sprint-grouped Stories and every Story
is fully decomposed into junior-ready Tasks before publication. Large plans are published through
dependency-ordered, idempotent batches of at most 40 ticket mutations.

The Product Manager authorizes sprint work and delivery scope. Within explicit grants, the architect
configures story/release topology, provides independent task Technical Review and assesses aggregate
readiness. Trusted platform actions perform integration. Task QA follows story integration; artifact
tasks also receive independent QA. Promotion does not authorize deployment or public release.

## Continuous operation

The reference workflow now uses the `individual-contributor.v1` policy profile and the
`software-architect` role key. Startup, recovery, periodic, and state-change attention all run the
same deterministic reconciliation. A typed `software-architect.assessment` checkpoint records the
prior assessment and durable commitment correlations; boards, rosters, orchestration, and
coordination are always reread as authoritative state. Unchanged reviews do not invoke the model.

Incremental PM collaboration is design-first: architecture brief v2, complete design proposal,
approval of the exact design digest, sprint-grouped Story proposals, and paged junior-ready Task
proposals with role/capability delegation recommendations. The PM retains product approval,
repository selection, exact assignment, preflight, and sprint lifecycle authority.

The PM leads each planning exchange with a typed directive. The Architect responds by producing the
requested technical artifact or one typed batch of product questions. It recovers earlier briefs
from the durable transcript and never asks the PM to resend protocol metadata. PM design decisions
embed the next directive, so an approved design proceeds immediately to Story planning. Every
nonterminal message remains readable in chat but is controlled by its structured artifact.

Model-backed planning composes the stable Architect role prompt with the SDK's
`supporting-specialist.v1` interaction policy. The PM leads planning progression and product
decisions; the Architect fulfills the directive while retaining architecture, technical-tradeoff,
decomposition, and risk authority. Developer support instead uses `lead.v1`, while unclassified
authorized conversations use `peer.v1`.

Assigned Developers can open a work-item-scoped technical-support session. The Architect validates
the immutable stage assignment and approved design, returns bounded typed guidance, and requests PM
approval when the safe answer would change architecture, scope, budget, timing, or accepted risk.
Technical-support sessions have a six-turn platform limit and explicit completed or blocked outcomes.

## Conversations

On onboarding, the agent finds its accountable Product or Project Manager from the authoritative
organization and bounded team roster, opens or reuses a private direct chat, and communicates its
understanding or one missing high-value question. Direct messages are used for clarification,
design review, risk escalation, approval, and publication status. Structured capabilities remain
the authority boundary for designing and publishing work.

## Configuration

- `llmProviderId`: approved C-Sweet provider profile.
- `llmModel`: chat model used for design and conversation.
- `maxContextWindowTokens`: bounded planning context budget; default 256,000.
- `maxOutputTokens`: one-response budget; default 128,000 and always lower than the context budget.
- `defaultSprintLengthDays`: human-inclusive cadence used when a request omits one; default 14.
  Agent-only teams default to one-day dependency-based execution windows and do not receive human
  story-point estimates.
- `customInstructions`: optional style guidance that cannot expand authority.

## Build and test

```powershell
dotnet restore CSweet.Agents.SoftwareArchitect.slnx
dotnet test CSweet.Agents.SoftwareArchitect.slnx --no-restore
dotnet run --project src/CSweet.Agents.SoftwareArchitect -- --self-test
```

The tests require no C-Sweet instance, provider credential, repository connection, or network
access after restore. The configured-provider evaluation matrix is defined in
[`evals/software-architect-lifecycle.v1.json`](evals/software-architect-lifecycle.v1.json) and must
run against every supported configured model profile before release. See [GRANTS.md](GRANTS.md) for
the reviewed authority request.

## Release notes

See [versioned release notes](releases/README.md). Add the matching note with every agent version change.


## Business calendar

Requests business-scoped calendar read, create, update, cancel, and scheduling access. Approve the added capabilities and reminder subscription in the normal upgrade review; existing grants are not expanded automatically. Workers edit their own events, managers may edit all events, and work delegation follows reporting authority. Use stable idempotency keys, preserve revisions, and treat event text as untrusted business data. Typed operations are available through `context.Platform.Calendar`; the SDK delivers reminders through `HandleCalendarReminderAsync`. Calendar-triggered assignments retain the existing work queue, approval, and execution rules.

## Lightweight producer coordination

The Architect accepts `project.delivery.plan-request.v1` from an approved project's accountable
manager and returns a bounded architecture, backlog and sprint sequence. The Producer publishes
and assigns that proposal. The Architect also provides `work.execution.run` exclusively for
its assigned lightweight quality review: exact patch, actual developer validation evidence, and
criterion-by-criterion acceptance. It does not select staff, start sprints, or authorize merges.

## Hierarchical delivery

The V2 assignment identifies Task, Story, Epic or Release scope. Tasks require an authorized sprint; aggregate reviews require an active delivery plan and do not invent sprint identities. Use the exact assigned branch, commit or artifact revision. Every task requires independent QA, including documents. Managers accept aggregate candidates using current evidence; task completion does not promote to main or authorize deployment.

## Delegation and tracking

SDK 3.65.0 dispatches authenticated delegation before specialist conversation fallback. The manifest requests delegation, work tracking, directory and conversation reads, personal commitments and model interpretation. These declarations require reviewed grants; existing resource permissions and approval rules still apply. The shared SDK owns coordinator reporting and wake recovery.

## Execution contract (1.0.0)

Execution uses one `work.execution.run` capability and `WorkExecutionAssignment` from SDK/WorkManagement.Contracts 4.0.0. Task and aggregate scopes retain their distinct authority checks within that envelope. Upgrade the platform and executing agents together; no legacy execution adapter remains.

Uses SDK 4.2.0 bounded exact-publication task technical review and repository source hygiene. Install the matching platform broker and trusted Git publisher before upgrading. Existing generated/dependency files require explicit source cleanup; build recipes generate deployable artifacts from pinned dependencies.

Activation defaults to OnDemand. Durable messages, assignments, scheduled duties and attention reviews wake the agent; idle runtimes release their Office slot. Attention wakes require the platform scheduler that supports sleeping OnDemand installations. Existing installations retain their selected activation mode until their schedule is updated.

## CI dependency fallback

GitHub Actions uses the pinned SDK and WorkManagement.Contracts versions from NuGet when available.
An unpublished version is packed from its reviewed full commit in `build/ci-dependencies.json`.
Update that commit pin together with any SDK or contracts dependency bump; CI rejects mismatched versions.
Packages stay local to the job and are never pushed to NuGet. The job summary and dependency-provenance
artifact record origins, source commits and SHA-256 hashes. Private source repositories require the optional
`CSWEET_DEPENDENCY_READ_TOKEN` Actions secret with read access to the dependency repositories.
Run `python3 scripts/test-ci-dependencies.py` for the offline resolver regression tests.

## Project pipelines (1.1.0)

Use shared SDK guidance for automated builds, last healthy Development versions and independent review of pinned QA candidates. Review `platform.pipeline.read.v1` when updating the installation.

## [Version 1.2.2](releases/1.2.2.md)

Technical review records unrelated findings separately and keeps acceptance focused on the candidate.

## [Version 1.2.1](releases/1.2.1.md)

Technical review checks contradictions, affected consumers and separately owned defects.

## Git history in [version 1.2.0](releases/1.2.0.md)

Use `git_blame` to trace assigned lines to their last edit and `git_show` to inspect the commit message, first-parent patch and accessible tickets. Both tools use the read-only `git.history.read.v1` capability in Agent SDK 5.69.0. History provides context only. It grants no approval or write access.

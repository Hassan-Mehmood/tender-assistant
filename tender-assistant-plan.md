# Tender Assistant: project plan

**Working title.** Check that the final name is free before launch.
**Plan date:** 26 December 2026. Prices, laws and competitors were checked on this date.

## 1. The project in one minute

Saudi companies that want government work must read a long Arabic PDF called a tender booklet (كراسة الشروط والمواصفات). It can contain a hundred or more things they must do or submit. Missing one can get a bid rejected.

The Tender Assistant reads that PDF and produces a checklist of every requirement. Each requirement shows **its exact quote, highlighted on the original page**, and the project publishes **a measured accuracy score**.

Later phases add a bid/no-bid score, questions and answers, proposal drafting and team tracking.

**Main goal:** help you get hired as a .NET developer in Saudi Arabia.
**Second goal:** be ready to become a product, without building billing now.

### Decisions already made

| Topic | Decision |
|---|---|
| Purpose | Portfolio project, built so real companies could be added later |
| What makes it different | Proof on the page, plus a published accuracy score |
| Time | 10-20 hours a week, 7 phases, about 16 weeks |
| Budget | $10-30 a month for AI and hosting |
| Backend | ASP.NET Core on .NET 10, C# |
| Frontend | React + TypeScript |
| Database and hosting | SQL Server / Azure SQL, Azure Container Apps |
| AI model | **Not decided.** Chosen by testing (section 7) |
| Screen languages | Arabic and English from phase 1 |
| Scanned PDFs | Added in phase 3 |
| Public launch | After phase 3, about week 7 |
| Accuracy target | Find at least 90% of requirements |
| Demo access | Samples open to everyone, uploads by invite code |
| Order after the core | Decide, Ask, Write, Team |

### How to use this document

- **You:** read sections 1-4 now. Read each phase in section 8 just before you start it.
- **Claude Code or another AI tool:** put this file in the project's root folder. Prompts are in section 13.
- **Recruiters and mentors:** sections 1, 6 and 8 explain the project.

---

## 2. Who else does this

This market is **not** empty. At least eight products target Saudi bidders. These are the five whose websites were read for this plan. "Not stated" means the pages read did not mention it, not that the feature is missing.

| Product | Reads the booklet | Links to source | Publishes accuracy | Price from |
|---|---|---|---|---|
| [Palmar](https://palmar.ai/en) | Yes | "Source-linked"; page or quote not stated | Not stated | SAR 199/month |
| [BidFlow](https://bidflow.net/) | Yes | Not stated | Not stated | Free; SAR 299/user/month |
| [Tendermeister](https://tendermeister.com/sa/) | Yes | Not stated | Not stated | SAR 1,299/month |
| [Technical Proposal](https://technicalproposal.com/en/) | Yes | Not stated | Not stated | Free; SAR 300/month |
| [RFxAI](https://www.rfxai.com/ksa) | Not stated | Not stated | Not stated | SAR 250/month |

Palmar claims 1,600+ customer companies. That is its own figure.

**What this means**

- Don't claim to be the first or only one. A Saudi interviewer may already use one of these.
- Don't claim nobody else links to the source. Palmar advertises "source-linked" requirements. Try its product yourself before you compare.
- Do say: "Many tools give you a list. Mine shows the proof on the page and publishes how often it is wrong."
- Treat income as a bonus. The value here is in getting hired.

---

## 3. What a tender booklet contains

You need this vocabulary to build the app and to talk about it in interviews. The list is based on [a guide to preparing booklets](https://tenderx.ai/ar/blog/how-to-write-kurrasat-al-shurut) and [an IT tender guide](https://saudisoftware.co/etimad-software-development-tender/). Both are company blogs, so check legal details against the law itself.

| Category used in the app | Arabic | Typical content |
|---|---|---|
| Eligibility documents | الوثائق النظامية | Zakat or tax, social insurance (GOSI), Chamber of Commerce and Saudization certificates |
| Guarantees | الضمانات | Bid guarantee, usually 1-2% of the bid value; final guarantee, usually 5% |
| Dates | المواعيد | Question deadline, submission deadline, how long the bid stays valid |
| Submission format | طريقة التقديم | One or two files. A price inside the technical file can exclude you |
| Technical proposal | العرض الفني | Understanding, method, timeline, team, past projects |
| Financial proposal | العرض المالي | Price table (جدول الكميات), payment schedule |
| Evaluation | معايير التقييم | Weights and pass mark, such as 70 out of 100 |
| Scope and deliverables | نطاق العمل | What must be built or delivered |
| Team and qualifications | فريق العمل | Roles, years of experience, certificates |
| Security and data | أمن المعلومات | Cybersecurity controls, hosting location, data protection |
| Local content | المحتوى المحلي | Local spending and Saudi staffing commitments |
| Penalties and contract terms | الغرامات | Delay penalties, termination, warranties |

**The law is changing right now.** A new Government Tenders and Procurement Law replaces the 2019 one. It takes effect [120 days after publication](https://www.clydeco.com/en/insights/2026/10/saudi-arabia-new-government-tenders-procurement), reported as about 2 January 2027. For the app, this means:

- Never write legal numbers into the code. Read them from the tender, or keep them in a settings table with a "law version".
- Store the issue date of each tender.

---

## 4. Functional requirements: what the app does

**P** is the phase that delivers it. "Must" items are needed to finish the phase. "Should" items can slip.

### Reading the PDF

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F1 | Upload a PDF of up to 50 MB and 200 pages | 1 | Must |
| F2 | See a clear message for a wrong file type, a locked PDF or a file that is too big | 1 | Must |
| F3 | See the original page beside its clean Arabic text | 1 | Must |
| F4 | Repair Arabic text: correct letter order, joined letters and spacing | 1 | Must |
| F5 | Switch between Arabic (right-to-left) and English screens | 1 | Must |
| F6 | Be told when a page is scanned and can't be read yet | 1 | Must |
| F7 | Read scanned pages with text recognition (OCR) | 3 | Must |
| F8 | See which pages came from OCR, since they are less reliable | 3 | Must |

### Requirements checklist

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F9 | Start an analysis and watch live progress | 2 | Must |
| F10 | Get each requirement with Arabic text, English summary, category, mandatory or optional, page number and exact quote | 2 | Must |
| F11 | Click a requirement and jump to its page with the quote highlighted | 2 | Must |
| F12 | See each item marked **Verified**, **Needs review** or **Not found on page** | 2 | Must |
| F13 | Filter by category, status and mandatory; search the text | 2 | Must |
| F14 | See key dates and the bid guarantee at the top | 2 | Should |
| F15 | Merge duplicates that appear on several pages, keeping every page reference | 2 | Should |
| F16 | Export the checklist to Excel | 2 | Should |

### Review and accuracy

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F17 | Accept, edit, reject or add a requirement by hand | 3 | Must |
| F18 | See who changed what, and when | 3 | Must |
| F19 | Open a public accuracy page with results, method and test size | 3 | Must |
| F20 | Compare AI models on accuracy, cost and speed | 3 | Must |
| F21 | Explore sample tenders without logging in | 3 | Must |
| F22 | Upload a file using an invite code with a limited number of uses | 3 | Must |
| F23 | Delete an uploaded tender and everything made from it | 3 | Must |

### Decide: bid or no bid

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F24 | Keep a company profile: certificates with expiry dates, past projects, team, classifications | 4 | Must |
| F25 | See each mandatory requirement marked Met, Gap or Unknown, with the reason | 4 | Must |
| F26 | Get a Bid, Consider or No bid suggestion showing how it was worked out | 4 | Must |
| F27 | Be warned about certificates that expire before the submission date | 4 | Must |
| F28 | Override the suggestion and record why | 4 | Should |

### Ask the tender

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F29 | Ask questions in Arabic or English | 5 | Must |
| F30 | Get answers with clickable page references | 5 | Must |
| F31 | Be told "this tender doesn't say" instead of getting a guess | 5 | Must |
| F32 | See the answer appear as it is written | 5 | Should |
| F33 | Turn an answer into a checklist item | 5 | Should |

### Write the proposal

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F34 | Generate an outline based on the tender's evaluation criteria | 6 | Must |
| F35 | Draft section by section, using only the company profile and the tender | 6 | Must |
| F36 | See a visible placeholder wherever company facts are missing | 6 | Must |
| F37 | See which requirements the draft covers and which it misses | 6 | Must |
| F38 | Edit the draft and export it to Word with correct right-to-left layout | 6 | Must |

### Work as a team

| ID | The user can / the app will | P | Priority |
|---|---|---|---|
| F39 | Register, log in and belong to a company | 7 | Must |
| F40 | Have a role: Owner, Editor or Viewer | 7 | Must |
| F41 | Assign a requirement to a person with a due date and status | 7 | Must |
| F42 | See teammates' changes live, without refreshing | 7 | Must |
| F43 | Comment on a requirement | 7 | Should |
| F44 | See a progress board with overdue items | 7 | Should |

### Not included

Billing, a mobile app, automatic collection of tenders from Etimad (the government tender platform), submitting bids, price estimation and legal advice.

> **Why no automatic collection from Etimad:** its [developer portal terms](https://apiportal.etimad.sa/en/node/107) limit use to test applications and forbid sharing the data. Users upload their own PDFs instead.

---

## 5. Non-functional requirements: how well it does it

These targets are proposals. Measure them, then adjust with a written reason.

| ID | Area | Target | How to check |
|---|---|---|---|
| N1 | Accuracy: found | At least 90% of real requirements found on unseen tenders | Benchmark (section 7) |
| N2 | Accuracy: correct | At least 85% of listed items are real requirements | Benchmark |
| N3 | Proof | 100% of "Verified" items have their quote on the stated page | Automated test; the code decides, never the AI |
| N4 | Reading speed | 60-page text PDF shown within 15 seconds | Timed test |
| N5 | Analysis speed | 60-page checklist within 5 minutes | Logged on every run |
| N6 | Screen speed | Click to highlight within 1 second | Browser test |
| N7 | First visit | App may wake from sleep; show a friendly loading screen, target under 60 seconds | Manual test after an idle hour |
| N8 | AI cost | At most $2 per 60-page tender | Cost saved with every run |
| N9 | Monthly spend | Hard stop at $20 for AI, set at the provider **and** in the app | Test with a tiny limit |
| N10 | Reliability | An interrupted analysis continues from the last finished part | Stop the app mid-run |
| N11 | Honest failure | If some pages fail, show the partial result and name those pages | Forced-failure test |
| N12 | File safety | Check real file content, not just the name; never serve files publicly | Upload a renamed file |
| N13 | AI safety | Text inside a tender is data, never instructions; the AI has no tool that changes or sends anything | Test PDF containing "ignore your instructions" |
| N14 | Secrets | No keys in code or Git history | Secret scanning on GitHub |
| N15 | Abuse | Limit requests per visitor; invite codes expire | Load script |
| N16 | Privacy | Samples are public tenders only; invited uploads are deleted after 7 days | Scheduled job plus test |
| N17 | Openness | Tell uploaders which AI provider sees the file and how long it keeps it | Text beside the upload button |
| N18 | Company separation | One company can never see another's data | Automated test for each endpoint |
| N19 | Arabic quality | Right-to-left layout, mixed Arabic and English, Hijri and Gregorian dates, both digit styles | Review by an Arabic reader |
| N20 | Accessibility | WCAG 2.2 AA contrast and full keyboard use | Browser audit plus manual check |
| N21 | Maintainability | Quote checking and Arabic repair at least 90% covered by tests | Coverage report |
| N22 | Swappable parts | Changing the AI model is a settings change | Run two models from one build |
| N23 | Monitoring | Each run logs time, tokens, cost, model and failures, but not document text | Log review |

**Data protection.** Saudi Arabia's Personal Data Protection Law is [being enforced](https://www.clydeco.com/en/insights/2026/03/enforcement-of-the-saudi-pdp-law), with fines up to SAR 5 million. Tenders can include names and phone numbers. Using public tenders and short storage lowers the risk. Get proper advice before accepting real customers.

---

## 6. Technology: what to use for each job

### The whole system

```
 Browser: React + TypeScript (Arabic / English)
   |  normal requests              ^  live progress (SignalR)
   v                               |
 ASP.NET Core API  ----------------+
   |            |             |
   |            |             +--> File storage (Azure Blob)
   |            +--> SQL Server / Azure SQL
   v
 Background jobs (Hangfire)
   |
   +-- 1. Read PDF text and word positions   (PdfPig)
   +-- 2. Repair Arabic text                 (our C# code)
   +-- 3. Scanned page? Use OCR              (Azure Document Intelligence)
   +-- 4. Find requirements                  (any AI model, via IChatClient)
   +-- 5. Check each quote against its page  (our C# code)
   +-- 6. Save, with status and cost
```

Step 5 is the heart of the project. **The AI suggests. Ordinary code checks.**

### Choices and reasons

| Job | Use | Why | Also considered |
|---|---|---|---|
| Web API | ASP.NET Core, .NET 10 | Long-term support version; matches Saudi listings | .NET 11: shorter support period |
| Structure | One app with clear layers | Easy to learn, run and explain | Microservices: too much work for no benefit here |
| Database | SQL Server 2025 in Docker for development, Azure SQL online | Common in Saudi .NET listings; [free monthly allowance](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer) | PostgreSQL: more mature AI search |
| Database access | Entity Framework Core 10 | Standard in .NET; [supports AI search on SQL Server 2025](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/vector-search) | Dapper: faster, but more SQL to write |
| PDF text | [PdfPig](https://github.com/UglyToad/PdfPig) | Free (Apache 2.0), pure C#, gives letter positions for highlighting | PyMuPDF: strong, but its AGPL licence is awkward for a product |
| Arabic repair | Our own C# code | The least predictable part, and a great interview story | Paid PDF libraries |
| OCR | [Azure Document Intelligence](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/language-support/ocr?view=doc-intel-4.0.0) | Supports printed and handwritten Arabic; 500 free pages a month | An AI model that reads images; test both |
| AI connection | [Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai) | One interface for many AI providers, so the model can change | A provider's own library: ties the app to it |
| AI output | [Structured output](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/structured-output) | The answer arrives as C# objects, not loose text | Parsing free text: fragile |
| Long jobs | [Hangfire](https://docs.hangfire.io/en/latest/) | Survives restarts, retries, has a dashboard | Built-in BackgroundService: loses queued work on restart |
| Live updates | [SignalR](https://learn.microsoft.com/en-us/aspnet/core/tutorials/signalr) | Built into ASP.NET Core | Refreshing every few seconds |
| Frontend | React + TypeScript + [Vite](https://vite.dev/guide/) | Named in Saudi listings; strong PDF tools | Angular, Blazor |
| Screen components | [Mantine](https://mantine.dev/styles/rtl/) | Built-in right-to-left support | Hand-built components |
| PDF highlighting | [react-pdf-highlighter-extended](https://github.com/DanielArnould/react-pdf-highlighter-extended) | Highlights can be saved on the server | Plain PDF.js: more work |
| Translations | [i18next](https://www.i18next.com/) | Widely used and well documented | Hand-written switch |
| Chat and tools | [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview) | Version 1.0 since April 2026; appears in AI + .NET job posts | Our own loop |
| Word export | [Open XML SDK](https://learn.microsoft.com/en-us/office/open-xml/open-xml-sdk) | Free, from Microsoft, supports right-to-left | Paid Word libraries |
| Login | ASP.NET Core Identity | Built in; no extra cost | Microsoft Entra: add if an employer asks |
| Tests | xUnit, Playwright, [AI evaluation libraries](https://learn.microsoft.com/en-us/dotnet/ai/evaluation/libraries) | Covers code, screens and AI quality | - |
| Hosting | [Azure Container Apps](https://azure.microsoft.com/en-us/pricing/details/container-apps/) | Free monthly allowance; sleeps when idle | A rented server with Docker |
| Automation | GitHub Actions | Tests and deploys on every change | Azure DevOps: also common in listings |

### The Arabic text problem

PDFs store letters by position on the page, not by meaning. Arabic often comes out damaged. Search results for real Saudi tender PDFs already show it:

| Comes out as | Should be | Cause |
|---|---|---|
| `اإلصدار` | `الإصدار` | The joined letters lam and alef are swapped |
| `ﻣﻦ` | `من` | Special display shapes instead of normal letters |

The repair, in this order:

1. Convert display shapes to normal letters (`Normalize(NormalizationForm.FormKC)`).
2. Detect whether a line is already in reading order. Reverse it only if it isn't. Reversing twice is a [common mistake](https://dev.to/support_confileo_ce7442eb/why-arabic-text-comes-out-backwards-when-you-extract-it-from-a-pdf-and-how-to-fix-it-548g).
3. Fix swapped lam-alef pairs.
4. Keep numbers and English words left-to-right inside Arabic lines.
5. Keep the raw text too, so every repair can be traced.

**This is the biggest technical risk. Test it in the first week on three real PDFs.** If PdfPig can't cope, try another reader, or send damaged pages to OCR.

### How a quote is checked

```
Take the quote and the page number given by the AI.
Simplify both texts: remove vowel marks and stretching, unify letter forms and spaces.

Quote is on that page                    -> Verified
Quote is on the page before or after     -> Verified, correct the page number
90% or more similar to text on the page  -> Needs review
Otherwise                                -> Not found on page
```

A quote can be real and still be misread by the AI. **Verified means "this text is on this page"**, not "this interpretation is right". Say so in the app.

### Main data

| Table | Holds |
|---|---|
| Organization, User | Company and people. `OrganizationId` is on every business table from phase 2 |
| Tender, TenderPage | File details; raw text, clean text, word positions, text or OCR |
| AnalysisRun | Model, prompt version, progress, tokens, cost, time |
| Requirement, Evidence | The requirement; its page, quote, position and status |
| ReviewAction | Every human change |
| InviteCode | Hashed code, uses left, expiry |
| CompanyProfile, Certificate, PastProject | Facts used to decide and to write |
| FitAssessment | Met, Gap or Unknown, with reasons |
| ChatMessage | Question, answer, page references |
| Proposal, ProposalSection | Draft text and requirements covered |
| Assignment, Comment | Teamwork |

### Folder layout

```
tender-assistant/
  src/
    Tender.Api/             web endpoints, SignalR, login
    Tender.Core/            rules with no outside dependencies:
                            Arabic repair, quote checking, scoring
    Tender.Infrastructure/  database, PDF, OCR, AI, storage
  web/                      React app
  tests/
    Tender.Core.Tests/
    Tender.Api.Tests/
    Tender.Benchmark/       accuracy tests
  benchmark/                tender list and correct answers
  docs/decisions/           one short note per big decision
```

---

## 7. Choosing the AI model and measuring accuracy

The model is chosen by evidence, in two steps.

**Step A, start of phase 2:** pick any one capable model so you can start building.
**Step B, phase 3:** run two or three models on the same tenders and choose with this rule:

> Pick the **cheapest** model that finds at least 90% of requirements and costs at most $2 per 60-page tender. If none does, pick the most accurate and improve the instructions.

### Starting shortlist

| Candidate | Price per million tokens (in / out) | Estimated cost, 60-page tender |
|---|---|---|
| Claude Opus 5.6 | $4 / $20 | about $1.00-1.90 |
| Claude Sonnet 5.6 | $2 / $10 | about $0.50-0.95 |
| One model from another provider, such as OpenAI or Google | Check when you start | Measure |

*How it was estimated:* 90,000-274,000 tokens in (from [published per-page figures](https://platform.claude.com/docs/en/build-with-claude/pdf-support)) and an assumed 30,000-40,000 out. Real cost may differ, so measure the first run.

Before choosing, check that the provider serves your country, how long it keeps data, and whether it trains on it. Claude Opus 5.6, for example, requires 30-day data retention.

### The test set

1. Collect **six public tenders**: four to improve with, two locked away for the final score.
2. For each one, list every requirement and its page by hand. This is the **answer key**.
3. Include at least one non-IT tender, one scanned tender and one with an unusual layout.
4. Run the app and compare it with the answer key.

These public PDFs were reachable on 26 December 2026:

- [King Saud University: IT project booklet](https://kai.ksu.edu.sa/sites/kai.ksu.edu.sa/files/users/user976/__%D9%83%D8%B1%D8%A7%D8%B3%D8%A9%20%D8%A7%D9%84%D9%85%D9%86%D8%B5%D8%A9%20%D8%A7%D9%84%D9%88%D8%B7%D9%86%D9%8A%D8%A9.pdf)
- [General Authority for Awqaf: consulting services, corporate identity](https://web.awqaf.gov.sa/system/files/2020-11/%D9%85%D8%B4%D8%B1%D9%88%D8%B9%20%D8%AA%D8%B7%D9%88%D9%8A%D8%B1%20%D8%A7%D9%84%D9%87%D9%88%D9%8A%D8%A9%20%D8%A7%D9%84%D9%85%D8%A4%D8%B3%D8%B3%D9%8A%D8%A9%20%D9%88%D8%AA%D8%B7%D8%A8%D9%8A%D9%82%D8%A7%D8%AA%D9%87%D8%A7%20-%20signed.pdf)
- [Majmaah University: building operation and maintenance template](https://www.mu.edu.sa/sites/default/files/2024-12/%D9%86%D9%85%D9%88%D8%B0%D8%AC%20%D9%83%D8%B1%D8%A7%D8%B3%D8%A9%20%D8%A7%D9%84%D8%AA%D8%B4%D8%BA%D9%8A%D9%84%20%D9%88%D8%A7%D9%84%D8%B5%D9%8A%D8%A7%D9%86%D8%A9%20%D9%84%D9%84%D9%85%D8%A8%D8%A7%D9%86%D9%8A%20%D8%A7%D9%84%D8%A5%D8%AF%D8%A7%D8%B1%D9%8A%D8%A9.pdf)

The Ministry of Finance also publishes official templates, including one for IT. The direct links failed when checked, so look for them on [mof.gov.sa](https://mof.gov.sa) in a browser.

Public availability doesn't automatically allow republishing. Check each site's terms before showing a full PDF in the demo. If unsure, link to the original.

> **You need an Arabic reader.** If you don't read formal Arabic well, ask or pay someone to check the answer keys. A wrong key makes the accuracy score meaningless.

### The numbers to publish

| Number | Meaning | Example |
|---|---|---|
| Found (recall) | Of all real requirements, how many did the app find? | 180 of 200 = 90% |
| Correct (precision) | Of everything it listed, how much was real? | 180 of 205 = 88% |
| Verified | How many listed items had their quote on the page? | 195 of 205 = 95% |

Always show the counts, not just percentages, and say how many tenders were tested. Two tenders is a small test. Be open about that.

---

## 8. The phases

Every phase ends with something you can **see**. Use the same tender throughout, so your screenshots tell one story.

| Phase | Weeks | Before | After |
|---|---|---|---|
| 1 Read | 1-2 | An unreadable stack of PDF pages | Page and clean Arabic text side by side |
| 2 Prove | 3-5 | Text you still have to read | A checklist; click an item and the page lights up |
| 3 Measure | 6-7 | "Trust me, it works" | A public site with an accuracy score |
| 4 Decide | 8-9 | A list of demands | A coloured verdict: bid or don't, and why |
| 5 Ask | 10-11 | Searching for answers | Ask in English, get the Arabic page |
| 6 Write | 12-14 | A blank Word file | A structured draft with coverage tracking |
| 7 Team | 15-16 | One person's tool | A shared live workspace |

**About the timing.** 16 weeks is 160-320 hours. You're new to .NET, so treat it as the best case and expect 20-24 weeks if you study properly. Don't skip the learning to stay on schedule: interviews test you, not the app.

### Before you start: one weekend

- [ ] Install the .NET 10 SDK, Node.js LTS, Git, Docker Desktop and VS Code or Visual Studio
- [ ] Create a GitHub repository and an Azure account
- [ ] Download the test tenders
- [ ] Do the [C# tour](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/) and build the [first web API tutorial](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api) by hand

---

### Phase 1: Read (weeks 1-2)

**What you'll see:** drop in a tender. The original page appears on one side, clean selectable Arabic on the other. Switch the app to English and the whole layout flips.

**Build**
- [ ] Test PdfPig on three real tenders **before anything else**
- [ ] API with upload, tender and page endpoints
- [ ] Arabic repair, with a unit test for every bug found
- [ ] Database tables for tenders and pages
- [ ] React app with both languages, upload and side-by-side view
- [ ] Scanned-page detection with a clear message
- [ ] Automatic tests on every push

**Learn first:** controllers and routing, dependency injection (how .NET hands your classes what they need), EF Core basics, React components and state.

**Done when**
- Three real tenders open, and an Arabic reader finds the text correct on 10 random pages from each
- A wrong, locked or oversized file gives a helpful message
- Requirements F1-F6 work

**Post:** "Why computers read Arabic PDFs backwards" with a before/after image.

**Be ready to answer:** Why did Arabic text come out wrong? What is dependency injection? Why keep the raw text?

---

### Phase 2: Prove (weeks 3-5)

**What you'll see:** press Analyze. A progress bar moves page by page and requirements appear. Click one, and the PDF jumps to the page with the sentence highlighted.

**Build**
- [ ] Choose a temporary AI model (section 7, step A) and set a spending limit first
- [ ] Split the tender into groups of 8-10 pages that overlap by one page
- [ ] Ask the AI for structured results: text, quote, page, category, mandatory
- [ ] Quote checker with thorough tests
- [ ] Merge duplicates
- [ ] Background jobs with Hangfire and live progress with SignalR
- [ ] Checklist with filters, and highlighting on the page
- [ ] Save tokens, cost and time for every run
- [ ] Excel export

**Learn first:** async/await, background jobs, how AI models and tokens work, JSON, unit testing.

**Done when**
- A 60-page tender finishes within 5 minutes and $2
- No item is shown as Verified unless the code found its quote
- Stopping and restarting the app doesn't lose the analysis
- A PDF containing "ignore your instructions" changes nothing
- F9-F13 work

**Post:** a 30-second video of clicking a requirement and watching the page light up.

**Be ready to answer:** How do you stop the AI making things up? Why a background job? Why overlap the pages?

---

### Phase 3: Measure and launch (weeks 6-7)

**What you'll see:** a public website. Anyone can explore sample tenders. An accuracy page shows how often the app is right, what it missed and which AI models were tested.

**Build**
- [ ] Six answer keys, checked by an Arabic reader
- [ ] Benchmark program that scores a model in one command
- [ ] Compare two or three models and record the decision
- [ ] Improve instructions using **only** the four practice tenders
- [ ] Accept, edit, reject and add screens with change history
- [ ] OCR for scanned pages
- [ ] Accuracy page, sample tenders, invite codes, delete, automatic clean-up
- [ ] Deploy to Azure with automatic releases and monitoring

**Learn first:** Docker basics, GitHub Actions, precision and recall, web security basics.

**Done when**
- The two locked tenders have been scored **once**, and that number is published
- At least 90% found. If it's lower, publish the real number and what you'll fix
- Visitors can browse samples without any AI cost
- The site works on a phone, in both languages
- F7, F8 and F17-F23 work

**Post:** "I tested AI models on Arabic government tenders. Here's what they missed." **This is your launch. Start applying for jobs now.**

**Be ready to answer:** How do you know it works? Why keep two tenders locked away? What does it get wrong?

---

### Phase 4: Decide (weeks 8-9)

**What you'll see:** fill in a company profile, and the checklist turns green, red and grey. A verdict appears at the top: "No bid: 2 mandatory gaps", with links to both.

**Build**
- [ ] Company profile with certificates, projects and team
- [ ] Plain C# rules for clear facts: expiry dates, years, counts, guarantees
- [ ] AI only for fuzzy matches, such as "similar project experience", always with a reason
- [ ] Verdict, score breakdown and override with a reason
- [ ] Two sample companies, one that fits and one that doesn't

**Learn first:** business rules, the difference between rules and AI judgement, testing with sample data.

**Done when**
- The two sample companies get different, explainable verdicts on the same tender
- Any mandatory gap prevents a plain "Bid"
- Missing information shows as Unknown, never as Met
- F24-F27 work

**Post:** the same tender judged for two companies, side by side.

**Be ready to answer:** Why not let the AI decide everything? How is the score calculated?

---

### Phase 5: Ask (weeks 10-11)

**What you'll see:** type "What happens if we deliver late?" in English. The answer appears word by word with a page link, and clicking it highlights the Arabic clause.

**Build**
- [ ] Split pages into passages and store an embedding for each (numbers that represent meaning)
- [ ] Search by meaning **and** by keyword, then combine the results
- [ ] Chat with Microsoft Agent Framework and two read-only tools: search the tender, open a page
- [ ] Check quotes with the phase 2 checker
- [ ] 30 test questions, including 10 the tender can't answer

**Learn first:** embeddings, retrieval-augmented generation (RAG: find the right text first, then let the AI answer from it), AI tools.

**Technology note:** in an [Arabic search study](https://arxiv.org/abs/2506.06339), BGE-M3 and multilingual-E5-large were the strongest embedding models tested, and splitting by sentence worked best. These are open models you'd have to host, possibly with a small Python service. Compare them with a paid API on your 30 questions. Exact search is enough at this size, so the experimental SQL Server features aren't needed.

**Done when**
- At least 27 of 30 test questions are handled correctly
- All 10 unanswerable questions get "this tender doesn't say"
- F29-F31 work

**Post:** asking in English and landing on the exact Arabic clause.

**Be ready to answer:** What is RAG? Why combine two kinds of search? How do you test a chatbot?

---

### Phase 6: Write (weeks 12-14)

**What you'll see:** press Draft. A structured proposal grows section by section while a coverage bar climbs. Download it as a properly formatted Arabic Word file.

**Build**
- [ ] Outline from the evaluation criteria, giving more space to higher-scoring parts
- [ ] Section-by-section drafting from the profile and tender only
- [ ] Bright placeholders for missing facts, such as "[add project reference]"
- [ ] Coverage view linking each requirement to a section
- [ ] Simple editor that keeps your edits when a section is regenerated
- [ ] Word export with right-to-left paragraphs **and** tables

**Learn first:** multi-step AI workflows, Word file structure ([right-to-left paragraphs](https://learn.microsoft.com/en-us/dotnet/api/documentformat.openxml.wordprocessing.bidi)), versioning.

**Done when**
- No company fact appears that isn't in the profile, checked by hand on two drafts
- Every mandatory requirement is shown as covered or missing
- The Word file opens correctly, and an Arabic reader approves the layout
- F34-F38 work

**Post:** from a 60-page tender to a first draft, as a sped-up screen recording.

**Be ready to answer:** How do you stop invented experience in a proposal? What should a person always write?

---

### Phase 7: Team (weeks 15-16)

**What you'll see:** open two browsers side by side. Assign a requirement in one and it moves in the other instantly. A board shows progress and overdue work.

**Build**
- [ ] Registration, login, companies and roles
- [ ] Data separation between companies, with tests that try to break it
- [ ] Assignments, due dates, statuses and comments
- [ ] Live updates with SignalR
- [ ] Safe handling when two people edit the same item
- [ ] Progress board

**Learn first:** authentication (who are you?) versus authorization (what may you do?), multi-tenancy, handling conflicting edits.

**Done when**
- Tests prove company A can't read company B's data through any endpoint
- A Viewer can't change anything, even by calling the API directly
- Changes appear in the other browser within 2 seconds
- F39-F42 work

**Post:** the two-browser live demo, plus an overview of the finished architecture.

**Be ready to answer:** How do you keep customers' data apart? What if two people edit the same thing?

---

## 9. Budget

| Item | Expected cost | Note |
|---|---|---|
| AI | $5-20 a month | Hard stop at $20. Samples are pre-computed, so visitors cost nothing |
| App hosting | $0 for light use | The free allowance covers about 200 hours a month at the smallest size, if the app sleeps when idle |
| Database | $0 for light use | 100,000 free vCore-seconds is about 55 hours awake at 0.5 vCore |
| OCR | $0 for testing | 500 free pages a month, but only the first 2 pages of each request, so send pages in pairs |
| File storage | Small | Check the Azure calculator |
| Your own web address | Optional | Looks more professional |

**Watch out:** something that checks the database constantly keeps it awake and uses up the free hours. Let the app sleep when idle, and choose the setting that pauses the database at the free limit instead of charging you. Set Azure budget alerts on day one.

---

## 10. Risks

| Risk | Chance | Damage | What to do |
|---|---|---|---|
| Arabic text comes out broken | High | High | Test in week 1; keep OCR as the backup |
| Schedule slips because .NET is new | High | Medium | Phases 1-3 are a complete portfolio project on their own |
| You can't explain code the AI wrote | High | High | Follow the rules in section 11 |
| Accuracy stays under 90% | Medium | Medium | Publish the real number and focus on mandatory items |
| Answer keys are wrong | Medium | High | Second check by an Arabic reader |
| "This already exists" in an interview | Medium | Medium | Name the competitors yourself and explain the difference |
| AI bill jumps | Medium | Medium | Two spending limits; invite codes |
| The new law changes booklet formats | Medium | Low | No legal numbers in code; add new tenders to the test set |
| Free hosting changes | Low | Medium | Runs in Docker, so it can move |

---

## 11. Making it count in interviews

The code will be written with AI help, and that's fine to say. What matters is that you understand it.

**Rules while building**

1. Before each feature, ask for the plan in plain language. Don't continue until you understand it.
2. After each feature, explain it out loud without looking. If you can't, ask again.
3. Write the quote checker's tests yourself. It's the most important code in the project.
4. For every big choice, write a short note in `docs/decisions`: what, why, and what you rejected.
5. Once a week, change something small by hand without AI.

**Your 30-second pitch**

> "Saudi companies lose bids by missing one line in a long Arabic tender. I built a .NET app that finds the requirements and proves each one on the page. I measured it on tenders it had never seen, and it found [X] of [Y]. The hardest part was Arabic text coming out of PDFs scrambled. I can show you how I fixed it."

**CV line, filled in with measured numbers only**

> Built an Arabic tender analysis platform (ASP.NET Core, React, Azure SQL) that extracts requirements with page-level proof, finding [X]% of requirements across [N] unseen tenders.

---

## 12. Resources

Start with the first link in each group.

**C# and .NET**
- [Get started with C#, free course](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/)
- [Build your first web API](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)
- [Entity Framework Core: first app](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
- [Common web app architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)

**React and right-to-left design**
- [Learn React](https://react.dev/learn)
- [TypeScript in 5 minutes](https://www.typescriptlang.org/docs/handbook/typescript-in-5-minutes.html)
- [RTL Styling 101](https://rtlstyling.com/posts/rtl-styling)
- [TanStack Query](https://tanstack.com/query/latest/docs/framework/react/overview)

**PDFs and Arabic text (phases 1 and 3)**
- [Why Arabic text comes out backwards](https://dev.to/support_confileo_ce7442eb/why-arabic-text-comes-out-backwards-when-you-extract-it-from-a-pdf-and-how-to-fix-it-548g)
- [PdfPig](https://github.com/UglyToad/PdfPig) and [PDF.js](https://mozilla.github.io/pdf.js/)
- Reference only: [Unicode normalization](https://www.unicode.org/reports/tr15/) and [bidirectional text](https://www.unicode.org/reports/tr9/)
- [KITAB-Bench](https://arxiv.org/abs/2502.14949), a research benchmark for Arabic OCR

**AI in .NET (phases 2, 3, 5 and 6)**
- [Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)
- [Structured output quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/structured-output)
- [Evaluation libraries](https://learn.microsoft.com/en-us/dotnet/ai/evaluation/libraries)
- [Contextual retrieval](https://www.anthropic.com/engineering/contextual-retrieval), on combining meaning and keyword search
- [Agent Framework overview](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)

**Security and hosting (phases 3 and 7)**
- [Keeping secrets out of code](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [File upload security checklist](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html)
- [Top 10 risks for AI apps](https://genai.owasp.org/llm-top-10/)
- [Rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [Login and access for web APIs](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization)
- [Deploy to Container Apps from GitHub](https://learn.microsoft.com/en-us/azure/container-apps/github-actions)
- [Monitoring with OpenTelemetry](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-enable)

**Saudi tenders**
- [Summary of the new procurement law](https://www.clydeco.com/en/insights/2026/10/saudi-arabia-new-government-tenders-procurement)
- [The 2019 law in English](https://misa.gov.sa/app/uploads/2025/08/Government-Tenders-and-Procurement-Law.pdf) (blocks automated checks, so open it in a browser)
- [IT tenders on Etimad, in Arabic](https://saudisoftware.co/etimad-software-development-tender/)

---

## 13. Prompts for Claude Code

**To start a phase**

```
Read tender-assistant-plan.md. We are starting Phase [N] only.
I'm a beginner in .NET. First explain what we'll build and which new ideas I
need, in plain language. Then list the steps. Wait for my OK before coding.
Don't add anything from later phases.
```

**To build one step**

```
Do the next unchecked step of Phase [N]. Write the tests with it and run them.
Then explain the three most important lines and why they are there.
Tick the step in the plan.
```

**To finish a phase**

```
Check every "Done when" point for Phase [N]. Show evidence for each one.
Be honest about anything that fails. Then ask me the interview questions one
at a time and correct my answers.
```

---

## 14. Still to decide

| Question | Decide by |
|---|---|
| Which AI model? | Temporary choice at the start of phase 2, final choice in phase 3 |
| Who checks the Arabic answer keys? | Before phase 3; ask early |
| Final product name and web address | Before launch in week 7 |
| Can full sample PDFs be shown, or only linked? | Before launch |
| Paid or self-hosted embedding model? | Phase 5 |
| Keep it as a portfolio project, or look for customers? | After phase 7 |

---

## 15. Word list

| Word | Meaning |
|---|---|
| API | The part of the app other programs talk to |
| Token | A small piece of text; AI services charge per token |
| Prompt | The instructions given to an AI model |
| Structured output | An AI answer in a fixed format that code can use |
| OCR | Turning a picture of text into real text |
| Embedding | Numbers that represent the meaning of text |
| RAG | Finding relevant text first, then letting the AI answer from it |
| Recall / precision | How much was found / how much of it was right |
| Multi-tenancy | Many companies sharing one app without seeing each other's data |
| Etimad | The Saudi government's tender platform |
| PDPL | Saudi Arabia's Personal Data Protection Law |
| Local content | Spending and jobs that stay in Saudi Arabia |

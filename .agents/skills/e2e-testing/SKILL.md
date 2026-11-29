---
name: e2e-testing
description: Run feature end-to-end cases documented in e2e-testing.md with the configured Playwright MCP, and save a screenshot for every case. Use after a change when browser-visible behavior needs validation.
metadata:
  short-description: Run documented E2E cases with Playwright screenshots
---

# E2E Testing

Run the E2E cases relevant to the current change and preserve visual evidence for each case.

1. Find the `e2e-testing.md` that documents the changed feature. Prefer a feature-local file; inspect its parent feature directory and the current diff to determine relevant cases. If no such file exists, ask for it or create the test case document only when the user requested that work.
2. Read the whole document. Identify each case's ID, setup, steps, expected result, and any required test data. Do not silently omit cases that are relevant to the change.
3. Confirm the app is available at the documented URL. Start it using project instructions only when needed. Use the configured Playwright MCP browser tools for navigation, interaction, assertions, and screenshots.
4. Run each relevant case independently where practical. Capture a screenshot for every case after observing its expected result. For failed cases, capture the failure state and any useful diagnostic view before cleanup. Never report a case as passed without checking its expected result.
5. Save evidence under `artifacts/e2e/<feature-or-run-id>/`, with one file per case such as `TC-001.png`. Keep evidence names aligned with case IDs. Do not overwrite prior runs; add a timestamp or unique run suffix when that directory already exists.
6. Report each case as passed, failed, blocked, or not run, with a short reason and a link to its screenshot. Record environment, base URL, and run time alongside the evidence in a concise `results.md` in the run directory.

Use only test accounts and data authorized for the environment. Avoid production data and destructive actions outside the documented test scope. Do not place passwords, tokens, or other secrets in screenshots or result files. If a case requires an unavailable account, service, or destructive setup, mark it blocked and explain what is missing; continue independent cases.

If Playwright MCP is unavailable, report the connection/setup issue and stop browser execution. Do not substitute another browser automation tool without user direction. Screenshots are required evidence for every case that was actually executed, including failures.

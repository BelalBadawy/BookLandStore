# Checklist: Banner Management Peer Review

**Purpose**: Formal peer review gate evaluating the completeness, clarity, and structural rigor of the Banner Management requirements (End-to-End Coverage, Deep Technical Scrutiny).
**Created**: 2026-02-22
**Feature**: [spec.md](../spec.md)

## 1. Domain Constraints & Edge Cases (Clarity & Coverage)

- [ ] CHK001 - Are the allowed image file extensions explicitly listed and unambiguous? [Completeness, Spec §FR-002]
- [ ] CHK002 - Is the behavior for image rejection explicitly defined for both the client side and the server side (e.g., error messages)? [Clarity, Spec §FR-002]
- [ ] CHK003 - Are date boundary conditions rigorously defined (e.g., what is the validation behavior if StartDate equals EndDate)? [Coverage, Spec §FR-005]
- [ ] CHK004 - Is the URL validation standard or format rule specified (e.g., does it require HTTP/HTTPS, are relative links allowed)? [Ambiguity, Spec §FR-003]
- [ ] CHK005 - Are constraints on `Subtitle` and `Description` length limits clearly specified in the domain? [Gap, Data Model]

## 2. Storefront Rendering Rules (Consistency)

- [ ] CHK006 - Are the tie-breaking rules for rendering order explicitly documented and unambiguous when `DisplayOrder` matches? [Completeness, Spec §FR-011]
- [ ] CHK007 - Does the spec define the visual fallback behavior if a banner image fails to load or the path is broken? [Edge Case, Gap]
- [ ] CHK008 - Are targeting precedence rules defined if multiple banners match differing page targets (e.g., "All Pages" vs "Home Page")? [Consistency, Spec §FR-010]
- [ ] CHK009 - Is the behavior of an active banner without a StartDate and EndDate explicitly stated? [Clarity, Spec §FR-010]

## 3. Architecture & Security (Technical Scrutiny)

- [ ] CHK010 - Are authorization/permission requirements explicitly defined for the new Admin endpoints? [Security, Gap]
- [ ] CHK011 - Is the storage directory path for uploaded images documented and validated against the hosting environment limitations? [Architecture, Research]
- [ ] CHK012 - Does the implementation plan explicitly mention the CQRS pattern and `IValidateMe` enforcement on all write commands? [Compliance, Plan §Constitution Check]
- [ ] CHK013 - Are the specific MediatR cache invalidation keys (`BannerCacheKeys.All`) designated for all mutating commands? [Completeness, Quickstart]

## 4. Entity Lifecycle & Soft Deletes (Coverage)

- [ ] CHK014 - Are soft-delete querying rules clearly defined (e.g., relying on EF Core global query filters vs manual logic)? [Implementation Scrutiny, Data Model]
- [ ] CHK015 - Is the restoration workflow parameters (UI and Endpoint) for a soft-deleted banner fully outlined in the requirements? [Completeness, Spec §US1]
- [ ] CHK016 - Does the data model encompass the required `DeletedAt` and `DeletedBy` audit fields prescribed by `IFullEntity`? [Consistency, Data Model]

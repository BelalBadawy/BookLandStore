# Feature Specification: Banner Management

**Feature Branch**: `001-banner-management`  
**Created**: 2026-02-22  
**Status**: Draft

## User Scenarios & Testing _(mandatory)_

### User Story 1 - Core Banner Administration (Priority: P1)

As a store admin, I want to create, edit, and soft-delete banners from the admin panel so I can manage promotional content independently.

**Why this priority**: Managing the banner content is the foundation of the feature. Without the ability to define banner attributes, no promotional visuals can exist.

**Independent Test**: Can be fully tested by creating a banner with required fields (Title, Page Target, Position, Display Order, URL, Image, Active state), soft-deleting it, and verifying it is removed from default views without being permanently erased.

**Acceptance Scenarios**:

1. **Given** the admin panel, **When** the admin creates a new banner with all required fields, **Then** it is saved successfully and appears in the banner list.
2. **Given** an existing banner, **When** the admin soft-deletes it, **Then** it is hidden from the default list and the storefront, but retained in the database with a deletion timestamp.
3. **Given** a soft-deleted banner, **When** the admin views the deleted records, **Then** they can restore the banner to an active state.

---

### User Story 2 - Image Upload & Validation (Priority: P1)

As a store admin, I want to upload an image for each banner by selecting a file from my device so the banner has a visual. The system should reject files that are not images or exceed 2MB and tell me clearly what went wrong.

**Why this priority**: A banner requires a visual element to be functional. Proper validation prevents broken layouts and server storage issues.

**Independent Test**: Can be tested by attempting to upload various valid and invalid files during banner creation and ensuring UI feedback and server validation are accurate.

**Acceptance Scenarios**:

1. **Given** the banner form, **When** the admin uploads a 1MB PNG file, **Then** the upload succeeds and the image is previewed/saved.
2. **Given** the banner form, **When** the admin uploads a 3MB JPG file, **Then** the system rejects it client-side and server-side with a clear "File exceeds 2MB" error.
3. **Given** the banner form, **When** the admin uploads a PDF file, **Then** the system rejects it with a "File type not supported" error.

---

### User Story 3 - Storefront Rendering and Visibility Rules (Priority: P2)

As a customer, I only see banners that are active, within their scheduled date range, targeted to the page I am on, rendered in their assigned position in ascending display order, and clicking a banner navigates me to its URL in the same tab.

**Why this priority**: Delivering the correct promotional content to the customer at the right time and place drives the business value of this feature.

**Independent Test**: Can be tested by configuring various banners with different pages, date ranges, and states, and verifying the customer storefront only renders the eligible ones in the correct layout sections and order.

**Acceptance Scenarios**:

1. **Given** an active banner targeted to the Home Page with valid dates, **When** a customer visits the Home Page, **Then** the banner is displayed in the correct position.
2. **Given** an active banner targeted to the Product Page, **When** a customer visits the Home Page, **Then** the banner is NOT displayed.
3. **Given** two active banners in the Top position on the Home Page, **When** a customer visits the Home Page, **Then** they are sorted by Display Order (ascending), and ties are broken by oldest creation date.
4. **Given** a visible banner, **When** a customer clicks it, **Then** they are navigated to the configured URL in the same browser tab.

---

### User Story 4 - Automated Scheduling (Priority: P3)

As a store admin, I want to set a Start Date and End Date for each banner so it automatically activates and deactivates on schedule without manual intervention.

**Why this priority**: While manual toggling works (P1/P2), automated scheduling removes operational overhead for time-sensitive promotions (e.g., weekend sales).

**Independent Test**: Test by setting start/end dates in the future and past, and observing visibility on the storefront without altering the "Is Active" toggle.

**Acceptance Scenarios**:

1. **Given** an active banner with a Start Date in the future, **When** a customer views the target page, **Then** the banner is not displayed.
2. **Given** an active banner with an End Date in the past, **When** a customer views the target page, **Then** the banner is not displayed.
3. **Given** the banner form, **When** the admin sets an End Date before the Start Date, **Then** the system rejects the input with an error.

### Edge Cases

- What happens if the End Date is set to a time before the Start Date? The system rejects the input with a validation error stating the End Date must follow the Start Date.
- What happens if two banners have the exact same display order, position, and page? The rendering order is automatically determined by creation date, with the oldest banner appearing first.
- What happens if an uploaded image exceeds 2MB or is not an image type? The upload is rejected on the client-side before form submission, and additionally blocked by server-side validation, ensuring clear UI error messages.

## Requirements _(mandatory)_

### Functional Requirements

- **FR-001**: System MUST allow store admins to create, edit, and soft-delete promotional banners.
- **FR-002**: System MUST accept banner image uploads in specific formats (jpg, jpeg, png, webp, gif) and enforce a maximum file size of 2MB, validating precisely on both client and server.
- **FR-003**: System MUST require a valid URL for each banner and always navigate customers to this URL in the same browser tab upon clicking.
- **FR-004**: System MUST allow admins to assign each banner a Position (Top, Bottom, or Left) and a Page Target (Home Page, Category Page, Product Page, or All Pages).
- **FR-005**: System MUST allow admins to set optional Start Date and End Date rules, structurally validating that End Date is after Start Date.
- **FR-006**: System MUST allow admins to set a numeric Display Order to govern sorting within local positions.
- **FR-007**: System MUST allow admins to manually toggle an "Is Active" state for each banner.
- **FR-008**: System MUST automatically assign the banner Title as the `alt` text for the image without separate manual input.
- **FR-009**: System MUST retain soft-deleted banners in the backend (with audit timestamps) while hiding them from customer view and default admin lists.
- **FR-010**: System MUST render banners on the storefront strictly when: Is Active is true, record is not soft-deleted, current date is >= Start Date (if set), current date is < End Date (if set), and the Page Target matches the current context or "All Pages".
- **FR-011**: System MUST sort displayed banners by Display Order ascending, using creation date as a fallback tiebreaker.

### Key Entities _(include if feature involves data)_

- **Banner**: Represents a promotional visual element. Must align with Constitution Principle IV (Comprehensive Audit).
  - Key attributes: Title (required), ImagePath/ImageData (required), Subtitle (optional), Description (optional), URL (required), DisplayOrder (required integer), IsActive (required boolean), Position (Top/Bottom/Left), PageTarget (Home/Category/Product/All), StartDate (optional), EndDate (optional).

## Success Criteria _(mandatory)_

### Measurable Outcomes

- **SC-001**: Admins can successfully create and publish a new banner with an uploaded image in under 2 minutes.
- **SC-002**: Invalid image sizes (>2MB) or formats are correctly rejected 100% of the time with explicit error messages.
- **SC-003**: Banners navigate users to the exact configured destination URL in the same tab 100% of the time.
- **SC-004**: The storefront seamlessly filters out banners that are inactive, outside their scheduled dates, or soft-deleted, maintaining correct layout rendering under all standard page loads.

# Itzin Development Plan

## Project Overview
The Itzin project is a web-based I Ching divination application that implements the ancient I Ching (Book of Changes) system through digital coin tossing methodology. This plan outlines the implementation approach for developing the full-stack .NET application with Angular frontend and ASP.NET Core Web API backend.

## Technology Stack

### Backend
- **Framework:** ASP.NET Core Web API (.NET 8.0)
- **Database:** SQLite with Entity Framework Core
- **Authentication:** JWT Bearer tokens
- **API Documentation:** Swagger/Swashbuckle

### Frontendp
- **Framework:** Angular (v17 or latest stable)
- **State Management:** RxJS/NgRx (as needed)
- **UI Components:** Angular Material with custom theming
- **Internationalization:** Angular i18n for multi-language support
- **HTTP Client:** Angular HttpClient with interceptors

### Development Tools
- **Version Control:** Git
- **Package Management:** NuGet (Backend), npm (Frontend)
- **Code Quality:** StyleCop (Backend), ESLint (Frontend)

## Implementation Phases

### Phase 1: Foundation & Core Features (Weeks 1-6)

#### Week 1: Project Setup and Architecture
- Set up repository structure
- Configure development environment
- Initialize ASP.NET Core Web API project
- Initialize Angular application
- Set up Entity Framework with SQLite
- Implement basic project structure and layering
- Configure CI/CD pipeline

#### Week 2: Database Design and Models
- Create database schema based on BRD entities
- Implement Entity Framework models:
  - User model
  - Hexagram model
  - HexagramLine model
  - Consultation model
- Set up database migrations
- Create seed data for hexagrams (placeholder data)
- Implement data access layer with Repository pattern

#### Week 3: Authentication & Authorization
- Implement JWT authentication
- Create User registration endpoint
- Create User login endpoint
- Implement email verification
- Create password reset functionality
- Implement middleware for JWT validation
- Create User profile management endpoints

#### Week 4: Core Hexagram Functionality
- Implement Hexagram database with 64 hexagrams
- Populate hexagram data (Chinese names, translations, interpretations)
- Create API endpoints for hexagrams:
  - GET /api/hexagrams (list all)
  - GET /api/hexagrams/{id} (get specific)
  - GET /api/hexagrams/{id}/lines (get hexagram lines)
  - GET /api/hexagrams/search?q={query} (search functionality)
- Implement multi-language support for hexagram content
- Create hexagram lookup services

#### Week 5: Coin Tossing and Hexagram Generation
- Implement secure random number generation for coin tosses
- Create coin tossing simulation service
- Implement hexagram calculation logic (BR-001)
- Create relating hexagram generation logic (BR-002)
- Implement validation for hexagram calculation
- Create API endpoints for consultation:
  - POST /api/consultations/toss (single toss)
  - POST /api/consultations (complete consultation)

#### Week 6: Consultation Processing
- Complete consultation creation workflow
- Implement business logic for consultation processing
- Create API endpoints for consultation history:
  - GET /api/consultations (user consultations)
  - GET /api/consultations/{id} (specific consultation)
  - PUT /api/consultations/{id}/notes (update notes)
  - DELETE /api/consultations/{id} (delete consultation)
- Implement consultation validation and integrity checks (BR-004)

### Phase 2: Frontend Development (Weeks 7-12)

#### Week 7: UI/UX Foundation
- Set up Angular application structure
- Configure routing system
- Implement responsive design foundation
- Create shared UI components
- Set up Angular Material theming
- Implement multi-language support (English/Russian)

#### Week 8: Authentication UI
- Create login component
- Create registration component
- Create password reset component
- Implement JWT token management in frontend
- Create user profile management component
- Implement email verification UI

#### Week 9: Landing Page and Navigation
- Create landing page with introduction to I Ching
- Implement navigation system
- Create footer with attribution information
- Implement responsive design for all screen sizes
- Add loading states and error handling UI

#### Week 10: Consultation Interface
- Create consultation screen
- Implement coin toss interface with animation
- Add progress indicator for tosses
- Create question input field
- Implement manual and auto-toss toggles
- Add visual feedback for toss results

#### Week 11: Results Display
- Create consultation results screen
- Display primary hexagram with Unicode symbols
- Show hexagram name (Chinese and English)
- Display full interpretation (Judgment, Image)
- Highlight changing lines with interpretations
- Display relating hexagram when applicable
- Add personal notes functionality

#### Week 12: History and Profile
- Create consultation history screen
- Implement search and filtering functionality
- Create dashboard component
- Implement profile settings page
- Add data export functionality
- Complete user management UI

### Phase 3: Design & Styling (Weeks 13-15)

#### Week 13: Traditional Design Implementation
- Implement traditional Chinese color scheme
  - Primary colors: Deep red (#8B0000), imperial gold (#FFD700), ink black (#1a1a1a)
  - Background: Aged parchment texture
- Integrate Chinese-inspired typography
- Add traditional Chinese borders and ornaments
- Implement font loading for Chinese and Cyrillic characters

#### Week 14: UI Enhancement
- Add traditional Chinese visual elements
- Implement animations (coin toss effects, page transitions)
- Apply styling to all components
- Ensure responsive design across all breakpoints
- Add loading states with yin-yang spinners
- Create confirmation dialogs with traditional frames

#### Week 15: Accessibility and Testing
- Implement WCAG 2.1 AA compliance
- Add keyboard navigation support
- Implement screen reader compatibility
- Add focus indicators
- Test with accessibility tools
- Finalize traditional design elements

### Phase 4: Advanced Features (Weeks 16-18)

#### Week 16: Dashboard and Analytics
- Implement user dashboard with statistics
- Add consultation counting features
- Create most frequently received hexagrams display
- Implement calendar view
- Add recent consultations widget

#### Week 17: Performance and Optimization
- Optimize database queries with proper indexing
- Implement caching for hexagram interpretation data
- Optimize API response times
- Implement pagination for large datasets
- Optimize frontend bundle sizes

#### Week 18: Export and Advanced Features
- Implement JSON/PDF export functionality
- Add advanced search capabilities
- Implement notes editing on past consultations
- Add data portability features
- Complete user statistics API

### Phase 5: Testing & Deployment (Weeks 19-21)

#### Week 19: Comprehensive Testing
- Write unit tests (minimum 70% coverage)
- Write integration tests for API endpoints
- Perform end-to-end testing with Cypress
- Conduct security testing
- Perform accessibility testing
- Load testing for 100 concurrent users

#### Week 20: Security Review & Optimization
- Conduct security audit
- Implement rate limiting
- Add protection against SQL injection/XSS/CSRF
- Verify secure random number generation
- Review authentication implementation
- Update dependencies for security fixes

#### Week 21: Deployment Preparation
- Prepare production deployment package
- Set up staging environment
- Conduct user acceptance testing
- Document API endpoints with Swagger
- Create deployment scripts
- Prepare production database

## Technical Implementation Details

### Backend Architecture
- Layered architecture: Controllers, Services, Repository, Data Access
- Use dependency injection throughout
- Implement proper logging with structured logging
- Use Mediator pattern for complex operations if needed
- Implement API versioning for future expansion

### Frontend Architecture
- Component-based architecture
- Service layer for API communication
- Guard for authentication protection
- Reactive state management using RxJS
- Proper error handling and user feedback
- Lazy loading for better performance

### Database Design
- Proper indexing for performance
- Use migrations for schema changes
- Implement soft deletes where appropriate
- Use transactions for data consistency
- Consider future scalability needs

### Security Implementation
- Password hashing with BCrypt or Argon2
- JWT token validation and refresh
- Input validation and sanitization
- Rate limiting for API endpoints
- HTTPS enforcement

## Quality Assurance

### Testing Strategy
- Unit tests for business logic and services
- Integration tests for API endpoints
- UI tests for critical user journeys
- Accessibility tests
- Performance tests
- Security tests

### Code Quality
- Follow .NET and Angular style guides
- Implement code analysis tools
- Use consistent naming conventions
- Implement proper documentation
- Conduct code reviews

### Performance Targets
- API response time < 200ms for standard requests
- Hexagram lookup and calculation < 50ms
- Page load time < 2 seconds on standard broadband
- Support for 100 concurrent users
- Optimized database queries with proper indexing

## Risk Management

### Technical Risks
- **Random number generation not truly random:** Use cryptographically secure RNG and implement testing
- **Chinese font rendering issues:** Use well-supported web fonts (Noto Serif SC) and test across browsers
- **Database performance degradation:** Implement proper indexing and plan migration path to PostgreSQL
- **Browser compatibility issues:** Comprehensive cross-browser testing and font fallbacks

### Content Risks
- **Content copyright issues:** Verify usage rights for iching-online.com and 64hex.ru; provide proper attribution
- **Russian translation quality:** Review translation consistency and engage Russian I Ching expert for validation
- **Content source unavailability:** Download and store all content locally with backup copies

### Cultural Considerations
- Ensure respectful representation of I Ching traditions
- Consult with cultural experts if possible
- Provide educational context about I Ching
- Balance traditional aesthetics with modern usability

## Success Criteria

### Technical Criteria
- All high-priority functional requirements implemented
- API response time targets met
- Security audit with no critical vulnerabilities
- Minimum 70% test coverage achieved
- 99.5% uptime during testing period

### User Experience Criteria
- User can complete full consultation workflow without errors
- Positive feedback from beta user group (> 80% satisfaction)
- Responsive design working properly on all device sizes
- Internationalization working correctly for English and Russian

### Business Criteria
- MVP completed within 3-4 months timeline
- Support for initial 100 concurrent users
- All BRD requirements met
- Scalable architecture for future enhancements

## Deliverables

### Phase 1 Deliverables
- Functional backend API with user authentication
- Complete hexagram database with 64 hexagrams
- Basic consultation functionality
- Database with proper schema and seed data

### Phase 2 Deliverables
- Fully functional frontend application
- All UI components implemented
- Complete authentication flow
- Consultation interface with coin toss simulation

### Phase 3 Deliverables
- Traditional Chinese aesthetic design applied
- Fully responsive interface
- Multi-language support (English/Russian)
- Accessible interface compliant with WCAG 2.1 AA

### Phase 4 Deliverables
- Dashboard with analytics
- History and profile management
- Export functionality
- Optimized performance

### Phase 5 Deliverables
- Production-ready application
- Complete test suite with minimum 70% coverage
- Deployed application with monitoring
- Documentation and user guides
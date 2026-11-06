# Event Catalogue

| Event | Producer | Consumers | Purpose |
|---|---|---|---|
| AssistanceRequestSubmitted | Assistance | Intelligence | Begin recommendation processing |
| AIRecommendationGenerated | Intelligence | Assistance | Attach recommendation and request human review |
| AIRecommendationReviewed | Assistance | Resources, Intelligence | Record human decision and continue workflow |
| ResourceAllocationRequested | Assistance | Resources | Begin reservation and allocation |
| ResourceAllocated | Resources | Assistance, Intelligence | Update case and notify stakeholders |
| ShelterAssigned | Operations | Assistance, Intelligence | Update case and notify stakeholders |
| VolunteerAssigned | Operations | Intelligence | Notify volunteer and record assignment |
| NotificationRequested | Any service | Intelligence | Deliver a notification once |

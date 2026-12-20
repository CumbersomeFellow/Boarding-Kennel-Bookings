# BoardingKennelBookings – Tasks

Last updated: 2026-12-03 (maintained by the `tasks` agent)

## In progress
- [ ] Owner edit popup (All Owners): form, `UpdateOwnerAsync`, dog list – written, uncommitted, untested

## Todo
- [ ] Edit popup for dogs (All Dogs) + `DogService.UpdateDogAsync`
- [ ] Edit popup for kennels (All Kennels) + `KennelService` update method
- [ ] Finish booking edit wiring (`HandleBookingEdit` in AllBookings, `EditBooking` in BookingService)
- [ ] Delete for owners, dogs, kennels, bookings (guard owners/dogs that have bookings)
- [ ] Form validation (required fields, email format) on owner/dog/kennel forms
- [ ] NavMenu: show kennel/building name entered by the user (`NavMenu.razor:74`)
- [ ] Remove template pages `Counter.razor` and `Weather.razor` and their nav links

## Done
- [x] Dashboard and dark blue theme across pages (abcd75a, bfd8243)
- [x] Page headers in top bar, smaller logo, form padding (56fa9ac, 88bcd58, 625fa7b)
- [x] Create Owner fields and DB update (354a8bb)
- [x] All Owners has selectedOwner to edit (dcc66c2)

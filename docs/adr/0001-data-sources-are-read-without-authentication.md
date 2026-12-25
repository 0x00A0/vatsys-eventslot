# Data sources are read without authentication

The plugin reads bookings from any link a data source describes, and it never sends a login, token or key. VATCAN bookings need none, and each protected API brings its own login flow, which would tie a general plugin to one division. A division whose bookings are protected adds that in its own fork.

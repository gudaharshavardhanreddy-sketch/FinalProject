$(document).ready(function() {
    // Function to handle the sorting logic
    $('.sort-btn-group button').on('click', function() {
        $('.sort-btn-group button').removeClass('active btn-dark').addClass('btn-outline-dark');
        $(this).removeClass('btn-outline-dark').addClass('active btn-dark');

        const sortBy = $(this).data('sort');
        const $container = $('.results-main .container');
        const $cards = $container.find('.bus-card');

        $cards.sort(function(a, b) {
            let valA, valB;

            if (sortBy === 'price') {
                // Sort by Price (Ascending)
                valA = parseFloat($(a).data('price'));
                valB = parseFloat($(b).data('price'));
                return valA - valB;
            } else if (sortBy === 'departure') {
                // Sort by Departure Time (Ascending)
                valA = parseInt($(a).data('departure'));
                valB = parseInt($(b).data('departure'));
                return valA - valB;
            } else if (sortBy === 'rating') {
                // Sort by Rating (Descending)
                valA = parseFloat($(a).data('rating'));
                valB = parseFloat($(b).data('rating'));
                return valB - valA;
            }
        }).appendTo($container);
    });
    
     // Trigger default sort (Cheapest) on page load
     $('.sort-btn-group button[data-sort="price"]').trigger('click');

    // Note: Filtering logic would be added here as the project grows.
});
(function(){
    document.addEventListener('DOMContentLoaded', function(){
        // reveal cards with IntersectionObserver
        var cards = document.querySelectorAll('.card-custom');
        if('IntersectionObserver' in window){
            var obs = new IntersectionObserver(function(entries){
                entries.forEach(function(entry){
                    if(entry.isIntersecting){
                        entry.target.classList.add('card-appear');
                        obs.unobserve(entry.target);
                    }
                });
            },{threshold:0.12});
            cards.forEach(function(c){ obs.observe(c); });
        } else {
            cards.forEach(function(c){ c.classList.add('card-appear'); });
        }

        // hover effects for icon buttons
        document.querySelectorAll('.icon-btn').forEach(function(b){
            b.addEventListener('mouseenter', function(){ b.style.transform = 'scale(1.04)'; });
            b.addEventListener('mouseleave', function(){ b.style.transform = 'scale(1)'; });
        });

        // small form helper: autofocus first input
        document.querySelectorAll('form').forEach(function(f){
            var el = f.querySelector('input,select,textarea');
            if(el) el.setAttribute('autocomplete','off');
        });
    });
})();

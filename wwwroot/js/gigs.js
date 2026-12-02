const searchBox = document.querySelector("[data-live-search]");
const searchResults = document.querySelector("#live-search-results");
let searchTimer;

searchBox?.addEventListener("input", () => {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(async () => {
        const term = searchBox.value.trim();
        searchResults.replaceChildren();
        if (term.length < 2) return;
        
        try {
            const response = await fetch(`/api/gigs?search=${encodeURIComponent(term)}`);
            if (!response.ok) return;
            
            const gigs = await response.json();
            
            gigs.slice(0, 5).forEach(gig => {
                const link = document.createElement("a");
                link.className = "search-result";
                link.href = `/Gigs/Details/${gig.id}`;
                
                const title = document.createElement("span");
                title.textContent = gig.title;
                
                const pay = document.createElement("span");
                pay.textContent = `$${gig.pay}`;
                
                link.append(title, pay);
                searchResults.append(link);
            });

            if (!gigs.length) {
                searchResults.textContent = "No gigs found yet.";
            }
        } catch (err) {
            console.error("Search error:", err);
            searchResults.textContent = "Search is temporarily unavailable.";
        }
    }, 250);
});

function showDeleteModal() {
    const overlay = document.getElementById('customModalOverlay');
    if (overlay) {
        overlay.style.display = 'flex';
    }
}

function closeDeleteModal() {
    const overlay = document.getElementById('customModalOverlay');
    if (overlay) {
        overlay.style.display = 'none';
    }
}

window.addEventListener('click', function(event) {
    const overlay = document.getElementById('customModalOverlay');
    if (event.target === overlay) {
        closeDeleteModal();
    }
});

document.querySelectorAll("[data-bid-form]").forEach(form => {
    form.addEventListener("submit", async event => {
        event.preventDefault();
        
        const status = form.querySelector("[data-bid-status]");
        const fields = new FormData(form);
        const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;
        const button = form.querySelector("button[type=submit]");
        
        if (!token) {
            console.error("CSRF Token missing");
            return;
        }

        button.disabled = true;

        try {
            const response = await fetch(form.dataset.endpoint, {
                method: "POST",
                headers: { 
                    "Content-Type": "application/json", 
                    "RequestVerificationToken": token 
                },
                body: JSON.stringify({ 
                    offer: Number(fields.get("Offer")), 
                    message: fields.get("Message") 
                })
            });

            const result = await response.json().catch(() => ({}));
            
            if (response.ok) {
                status.textContent = "Your bid was sent. The poster will see it on this page.";
                status.className = "small mt-2 text-success";
                form.reset();
            } else {
                status.textContent = result.detail || result.title || "Could not send your bid.";
                status.className = "small mt-2 text-danger";
            }
        } catch (err) {
            status.textContent = "Connection issue. Please try again.";
            status.className = "small mt-2 text-danger";
        } finally { 
            button.disabled = false; 
        }
    });
});

document.querySelectorAll("[data-message-form]").forEach(form => {
    form.addEventListener("submit", async event => {
        event.preventDefault();
        
        const status = form.querySelector("[data-message-status]");
        const input = form.querySelector('input[name="Body"]');
        const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;
        
        if (!token) return;

        try {
            const response = await fetch(form.dataset.endpoint, {
                method: "POST",
                headers: { 
                    "Content-Type": "application/json", 
                    "RequestVerificationToken": token 
                },
                body: JSON.stringify({ body: input.value })
            });

            if (!response.ok) throw new Error("Could not send your message.");
            
            const message = await response.json();
            
            // Create the message bubble
            const bubble = document.createElement("p");
            bubble.className = "message-bubble mine";
            bubble.textContent = message.body;
            
            // Append to list and scroll to bottom
            const list = form.parentElement.querySelector("[data-message-list]");
            list.append(bubble);
            list.scrollTop = list.scrollHeight;
            
            input.value = "";
            status.textContent = "Message sent.";
        } catch (error) { 
            status.textContent = error.message; 
        }
    });
});
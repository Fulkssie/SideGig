// Show matching gigs as a student types in the search box.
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
            if (!gigs.length) searchResults.textContent = "No gigs found yet.";
        } catch {
            searchResults.textContent = "Search is temporarily unavailable.";
        }
    }, 250);
});

// Send a student's bid without leaving the gig page.
document.querySelectorAll("[data-bid-form]").forEach(form => {
    form.addEventListener("submit", async event => {
        event.preventDefault();
        const status = form.querySelector("[data-bid-status]");
        const fields = new FormData(form);
        const token = form.querySelector('input[name="__RequestVerificationToken"]').value;
        const button = form.querySelector("button[type=submit]");
        button.disabled = true;
        try {
            const response = await fetch(form.dataset.endpoint, {
                method: "POST",
                headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
                body: JSON.stringify({ offer: Number(fields.get("Offer")), message: fields.get("Message") })
            });
            const result = await response.json().catch(() => ({}));
            status.textContent = response.ok ? "Your bid was sent. The poster will see it on this page." : (result.detail || result.title || "Could not send your bid.");
            status.className = response.ok ? "small mt-2 text-success" : "small mt-2 text-danger";
            if (response.ok) form.reset();
        } catch {
            status.textContent = "Connection issue. Please try again.";
            status.className = "small mt-2 text-danger";
        } finally { button.disabled = false; }
    });
});

// Send messages between the two students assigned to an active gig.
document.querySelectorAll("[data-message-form]").forEach(form => {
    form.addEventListener("submit", async event => {
        event.preventDefault();
        const status = form.querySelector("[data-message-status]");
        const input = form.querySelector('input[name="Body"]');
        const token = form.querySelector('input[name="__RequestVerificationToken"]').value;
        try {
            const response = await fetch(form.dataset.endpoint, {
                method: "POST",
                headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
                body: JSON.stringify({ body: input.value })
            });
            if (!response.ok) throw new Error("Could not send your message.");
            const message = await response.json();
            const bubble = document.createElement("p");
            bubble.className = "message-bubble mine";
            bubble.textContent = message.body;
            const list = form.parentElement.querySelector("[data-message-list]");
            list.append(bubble);
            list.scrollTop = list.scrollHeight;
            input.value = "";
            status.textContent = "Message sent.";
        } catch (error) { status.textContent = error.message; }
    });
});
